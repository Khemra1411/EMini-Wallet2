using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Transactions;

namespace EMini_Wallet;

internal record Account(int Id, string Name, string Email, string Phone);
internal record Wallet(int Id, string Name, string Number, string Currency, decimal Balance)
{
    public string Caption => $"{Name} ({Currency}) · {Number}";
}
internal record ActivityRow(int WalletId, string Wallet, string Currency, DateTime Date,
    string Reference, string Type, decimal Delta, string Status, string Note, string? OtherWalletSuffix)
{
    public bool Posted => Status.ToLowerInvariant() is "completed" or "success";
    public string Amount => $"{Delta:+#,##0.00;-#,##0.00;0.00} {Currency}";
}
internal record Card(int Id, int WalletId, string Label, string Type, string Digits, string Status,
    decimal Limit, bool Online, bool International, DateTime Expiry);

internal sealed class WalletStore(Account account, WalletPreferences? preferences = null)
{
    public Account User { get; private set; } = account;
    internal WalletPreferences Preferences { get; } = preferences ?? new(account.Id);
    private readonly Queue<ActivityRow> notifications = new();

    internal ActivityRow? NextNotification() =>
        notifications.TryDequeue(out var notice) ? notice : null;

    // All commands in a write operation enlist in the same transaction.
    private static T Run<T>(Func<SqlConnection, T> action)
    {
        using var scope = new TransactionScope(TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
        using var db = Database.CreateConnection();
        db.Open();
        var result = action(db);
        scope.Complete();
        return result;
    }

    private static SqlCommand Query(SqlConnection db, string sql, params (string Key, object? Value)[] args)
    {
        var command = new SqlCommand(sql, db);
        foreach (var (key, value) in args)
            command.Parameters.AddWithValue(key, value ?? DBNull.Value);
        return command;
    }

    private static List<T> Read<T>(string sql, int user, Func<SqlDataReader,T> map,
        params (string Key, object? Value)[] args) => Run(db =>
    {
        using var cmd = Query(db, sql, [("@user", user), .. args]);
        using var reader = cmd.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read()) rows.Add(map(reader));
        return rows;
    });

    private static byte[] Derive(string pin, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(pin, salt, 600000, HashAlgorithmName.SHA256, 32);

    private static string HashPin(string pin)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return $"v1:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(Derive(pin, salt))}";
    }

    private static bool MatchesPin(string pin, string stored)
    {
        if (stored.Split(':') is not ["v1", var salt, var hash]) return false;
        try
        {
            return CryptographicOperations.FixedTimeEquals(Derive(pin, Convert.FromBase64String(salt)),
                Convert.FromBase64String(hash));
        }
        catch (FormatException) { return false; }
    }

    internal static void Register(string name, string phone, string email, string pin, string confirm)
    {
        name = name.Trim();
        phone = phone.Trim();
        var error = AccountValidation.Email(email) ?? AccountValidation.FullName(name)
            ?? AccountValidation.Phone(phone) ?? AccountValidation.Pin(pin)
            ?? AccountValidation.Confirm(pin, confirm);
        if (error != null) throw new ArgumentException(error);
        email = email.Trim().ToLowerInvariant();
        var hash = HashPin(pin);
        Run(db =>
        {
            using var cmd = Query(db, """
                INSERT dbo.users(full_name,phone_number,email,pin_hash)
                OUTPUT inserted.user_id
                SELECT @name,@phone,@email,@hash
                WHERE NOT EXISTS (
                    SELECT 1 FROM dbo.users WITH (UPDLOCK, HOLDLOCK)
                    WHERE phone_number=@phone OR email=@email
                )
                """, ("@name", name), ("@phone", phone), ("@email", email), ("@hash", hash));
            if (cmd.ExecuteScalar() is not int id)
                throw new ArgumentException("That phone number or email is already registered.");
            return InsertWallet(db, id, "Main Wallet", "USD");
        });
    }

    internal static WalletStore Login(string identifier, string pin)
    {
        var error = AccountValidation.Identifier(identifier) ?? AccountValidation.Pin(pin);
        if (error != null) throw new ArgumentException(error);
        var matches = Run(db =>
        {
            using var cmd = Query(db, """
                SELECT TOP (2) user_id, full_name, pin_hash, email, phone_number FROM dbo.users
                WHERE status='Active' AND (phone_number=@key OR email=@key OR
                    (full_name=@key AND NOT EXISTS (
                        SELECT 1 FROM dbo.users WHERE phone_number=@key OR email=@key)))
                """, ("@key", identifier.Trim()));
            using var reader = cmd.ExecuteReader();
            var rows = new List<(Account User,string Hash)>();
            while (reader.Read())
                rows.Add((new(reader.GetInt32(0), reader.GetString(1),
                    reader.IsDBNull(3) ? "" : reader.GetString(3), reader.GetString(4)), reader.GetString(2)));
            return rows;
        });
        if (matches.Count > 1)
            throw new ArgumentException("Multiple matches. Use a unique phone number or email.");
        if (matches.Count == 1 && MatchesPin(pin, matches[0].Hash)) return new(matches[0].User);
        throw new ArgumentException("Incorrect login or PIN, or inactive account.");
    }

    internal Action<string, string> BeginPinChange(string currentPin)
    {
        if (AccountValidation.Pin(currentPin) is string error) throw new ArgumentException(error);
        var stored = Run(db =>
        {
            using var cmd = Query(db, "SELECT pin_hash FROM dbo.users WHERE user_id=@id AND status='Active'",
                ("@id", User.Id));
            return cmd.ExecuteScalar() as string;
        });
        if (stored == null || !MatchesPin(currentPin, stored))
            throw new ArgumentException("The current PIN is incorrect or the account is inactive.");

        // Keep only the verified hash between steps. A concurrent PIN change invalidates this update.
        return (newPin, confirm) =>
        {
            var invalid = AccountValidation.Pin(newPin) ?? AccountValidation.Confirm(newPin, confirm);
            if (invalid != null) throw new ArgumentException(invalid);
            if (MatchesPin(newPin, stored)) throw new ArgumentException("Choose a different PIN.");
            var replacement = HashPin(newPin);
            var changed = Run(db =>
            {
                using var cmd = Query(db, """
                    UPDATE dbo.users SET pin_hash=@replacement
                    WHERE user_id=@id AND status='Active' AND pin_hash=@verified
                    """, ("@id", User.Id), ("@verified", stored), ("@replacement", replacement));
                return cmd.ExecuteNonQuery();
            });
            if (changed != 1)
                throw new ArgumentException("Your account changed. Reopen Change PIN and verify your current PIN again.");
        };
    }

    internal void UpdateProfile(string name, string email)
    {
        var error = AccountValidation.FullName(name) ?? AccountValidation.Email(email);
        if (error != null) throw new ArgumentException(error);
        name = name.Trim();
        email = email.Trim().ToLowerInvariant();
        User = Run(db =>
        {
            using var cmd = Query(db, """
                UPDATE dbo.users SET full_name=@name, email=@email
                WHERE user_id=@id AND status='Active'
                  AND full_name=@oldName AND COALESCE(email, '')=@oldEmail
                """, ("@id", User.Id), ("@name", name), ("@email", email),
                ("@oldName", User.Name), ("@oldEmail", User.Email));
            if (cmd.ExecuteNonQuery() != 1)
                throw new ArgumentException("Your account has changed. Sign in again before editing your profile.");
            return User with { Name = name, Email = email };
        });
    }

    internal List<Wallet> Wallets(bool includeDeleted = false) => Read("""
        SELECT wallet_id, CASE WHEN status='Deleted' THEN CONCAT(wallet_name,' (deleted)') ELSE wallet_name END,
               wallet_number,currency,balance FROM dbo.wallets
        WHERE user_id=@user AND (status='Active' OR (@deleted=1 AND status='Deleted'))
        ORDER BY wallet_id
        """, User.Id, r => new Wallet(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetDecimal(4)),
        ("@deleted", includeDeleted));

    private const string ActivityQuery = """
        SELECT w.wallet_id,w.wallet_name,w.currency,t.created_at,t.reference_number,t.transaction_type,
            CASE WHEN t.sender_wallet_id=w.wallet_id THEN -t.amount ELSE t.amount END,t.status,COALESCE(t.note,''),
            RIGHT(otherWallet.wallet_number,4)
        FROM dbo.wallets w JOIN dbo.transactions t
          ON w.wallet_id=t.sender_wallet_id OR w.wallet_id=t.receiver_wallet_id
        LEFT JOIN dbo.wallets otherWallet ON otherWallet.wallet_id =
          CASE WHEN t.sender_wallet_id=w.wallet_id THEN t.receiver_wallet_id ELSE t.sender_wallet_id END
        WHERE w.user_id=@user
        """;

    private static ActivityRow ReadActivity(SqlDataReader r) =>
        new(r.GetInt32(0),r.GetString(1),r.GetString(2),
            DateTime.SpecifyKind(r.GetDateTime(3), DateTimeKind.Utc).ToLocalTime(),
            r.GetString(4),r.GetString(5),r.GetDecimal(6),r.GetString(7),r.GetString(8),
            r.IsDBNull(9) ? null : r.GetString(9));

    internal List<ActivityRow> History() =>
        Read(ActivityQuery + " ORDER BY t.created_at DESC,t.transaction_id DESC", User.Id, ReadActivity);

    private static int InsertWallet(SqlConnection db, int user, string name, string currency)
    {
        using var cmd = Query(db, """
            INSERT dbo.wallets(user_id,wallet_number,wallet_name,currency)
            OUTPUT inserted.wallet_id VALUES(@user,@number,@name,@currency)
            """, ("@user", user), ("@number", "PP"+Convert.ToHexString(RandomNumberGenerator.GetBytes(6))),
            ("@name", name), ("@currency", currency));
        return (int)cmd.ExecuteScalar()!;
    }

    internal void AddWallet(string name, string currency, decimal initial)
    {
        if (name.Trim().Length is 0 or > 50 || currency is not ("USD" or "KHR"))
            throw new ArgumentException("Choose a currency and a wallet name up to 50 characters.");
        var openingDeposit = Run(db =>
        {
            int id = InsertWallet(db, User.Id, name.Trim(), currency);
            return initial == 0 ? null : Post(db, id, "Deposit", initial, "", "Opening deposit", null);
        });
        if (openingDeposit != null) notifications.Enqueue(openingDeposit);
    }

    internal void DeleteWallet(int walletId) => Run(db =>
    {
        // Lock the active set so two simultaneous deletions cannot remove the last wallet.
        using var wallets = Query(db, """
            SELECT wallet_id,balance FROM dbo.wallets WITH (UPDLOCK)
            WHERE user_id=@user AND status='Active' ORDER BY wallet_id
            """, ("@user", User.Id));
        int count = 0;
        decimal? balance = null;
        using (var reader = wallets.ExecuteReader())
        {
            while (reader.Read())
            {
                count++;
                if (reader.GetInt32(0) == walletId) balance = reader.GetDecimal(1);
            }
        }
        if (balance == null) throw new ArgumentException("Wallet unavailable.");
        if (count == 1) throw new ArgumentException("Create another wallet before deleting your last wallet.");
        if (balance != 0) throw new ArgumentException("Transfer or withdraw the remaining balance first.");

        using var cards = Query(db, """
            SELECT TOP (1) payment_method_id FROM dbo.payment_methods
            WHERE wallet_id=@wallet AND card_label IS NOT NULL AND status<>'closed'
            """, ("@wallet", walletId));
        if (cards.ExecuteScalar() != null)
            throw new ArgumentException("Close all cards linked to this wallet, including frozen cards, first.");

        using var remove = Query(db, """
            UPDATE dbo.wallets SET status='Deleted'
            WHERE wallet_id=@wallet AND user_id=@user AND status='Active' AND balance=0
              AND NOT EXISTS (SELECT 1 FROM dbo.transactions
                  WHERE (sender_wallet_id=@wallet OR receiver_wallet_id=@wallet) AND status='Pending')
            """, ("@user", User.Id), ("@wallet", walletId));
        if (remove.ExecuteNonQuery() != 1)
            throw new ArgumentException("Wait for pending transactions to finish before deleting this wallet.");
        return walletId;
    });

    internal void Move(int walletId, string type, decimal amount, string recipient, string note, int? method = null)
    {
        var notice = Run(db => Post(db, walletId, type, amount, recipient.Trim(), note.Trim(), method));
        notifications.Enqueue(notice);
    }

    private ActivityRow Post(SqlConnection db, int walletId, string type, decimal amount, string recipient,
        string note, int? method)
    {
        if (amount <= 0 || amount > 9999999999999999.99m || decimal.Round(amount,2) != amount)
            throw new ArgumentException("Enter a positive amount with up to two decimal places.");
        if (note.Length > 255) throw new ArgumentException("Shorten the note to 255 characters.");
        if (type is not ("Deposit" or "Withdraw" or "Transfer")) throw new ArgumentException("Invalid action.");
        using var source = Query(db, """
            SELECT currency FROM dbo.wallets WITH (UPDLOCK)
            WHERE wallet_id=@id AND user_id=@user AND status='Active'
            """, ("@id", walletId), ("@user", User.Id));
        var currency = source.ExecuteScalar() as string ?? throw new ArgumentException("Wallet unavailable.");
        int? from = type == "Deposit" ? null : walletId;
        int? to = type == "Deposit" ? walletId : null;
        if (type == "Transfer")
        {
            using var find = Query(db, """
                SELECT TOP (2) w.wallet_id FROM dbo.wallets w JOIN dbo.users u ON u.user_id=w.user_id
                WHERE w.status='Active' AND u.status='Active' AND w.currency=@currency
                  AND (w.wallet_number=@key OR u.phone_number=@key OR u.email=@key)
                """, ("@key",recipient), ("@currency",currency));
            using var reader = find.ExecuteReader();
            if (!reader.Read()) throw new ArgumentException($"No active {currency} wallet found for this recipient.");
            to = reader.GetInt32(0);
            if (reader.Read()) throw new ArgumentException("Multiple wallets found. Enter the exact wallet number.");
            if (to == from) throw new ArgumentException("Select a different destination wallet.");
        }
        if (type == "Withdraw")
        {
            var error = WithdrawalError(recipient, method.HasValue);
            if (error != null) throw new ArgumentException(error);
            note = $"{recipient} · {note}";
            if (note.Length > 255) throw new ArgumentException("Shorten the note to fit the withdrawal details.");
        }
        if (method.HasValue)
        {
            using var check = Query(db, """
                SELECT payment_method_id FROM dbo.payment_methods WITH (UPDLOCK)
                WHERE user_id=@user AND wallet_id=@wallet AND payment_method_id=@method
                  AND card_label IS NOT NULL AND status='active' AND expires_on>=CONVERT(date,GETUTCDATE())
                  AND (@digits IS NULL OR last_four=@digits)
                """, ("@user",User.Id),("@wallet",walletId),("@method",method),
                ("@digits", type == "Withdraw" ? recipient : null));
            if (type == "Transfer" || check.ExecuteScalar() == null)
                throw new ArgumentException(type == "Withdraw"
                    ? "Check the last four digits and select an active card linked to this wallet."
                    : "Select an active card linked to this wallet.");
        }
        else if (type == "Withdraw")
        {
            // Direct withdrawals are only available on wallets without cards.
            using var linked = Query(db, """
                SELECT TOP (1) payment_method_id FROM dbo.payment_methods WITH (UPDLOCK, HOLDLOCK)
                WHERE user_id=@user AND wallet_id=@wallet AND card_label IS NOT NULL AND status<>'closed'
                """, ("@user", User.Id), ("@wallet", walletId));
            if (linked.ExecuteScalar() != null)
                throw new ArgumentException("Select an active card linked to this wallet.");
        }
        using var insert = Query(db, """
            INSERT dbo.transactions(reference_number,sender_wallet_id,receiver_wallet_id,payment_method_id,
                transaction_type,amount,status,note,completed_at)
            OUTPUT inserted.transaction_id
            VALUES(@ref,@from,@to,@method,@type,@amount,'Completed',@note,SYSUTCDATETIME())
            """, ("@ref",Guid.NewGuid().ToString("N")),("@from",from),("@to",to),("@method",method),
            ("@type",type),("@amount",amount),("@note",note));
        long id = (long)insert.ExecuteScalar()!;
        void Apply(int wallet, decimal delta)
        {
            using var update = Query(db, """
                UPDATE dbo.wallets SET balance=balance+@delta
                WHERE wallet_id=@wallet AND status='Active' AND currency=@currency AND balance+@delta>=0
                """, ("@delta",delta),("@wallet",wallet),("@currency",currency));
            if (update.ExecuteNonQuery()!=1) throw new ArgumentException("Insufficient funds or unavailable wallet.");
            using var entry = Query(db, """
                INSERT dbo.wallet_entries(transaction_id,wallet_id,amount_delta) VALUES(@id,@wallet,@delta)
                """, ("@id",id),("@wallet",wallet),("@delta",delta));
            entry.ExecuteNonQuery();
        }
        if (from.HasValue) Apply(from.Value,-amount);
        if (to.HasValue) Apply(to.Value,amount);
        // Select the initiating side even when both wallets belong to this user.
        using var receipt = Query(db, ActivityQuery + " AND t.transaction_id=@id AND w.wallet_id=@wallet",
            ("@user", User.Id), ("@id", id), ("@wallet", walletId));
        using var result = receipt.ExecuteReader();
        if (!result.Read()) throw new ArgumentException("Could not record the transaction.");
        return ReadActivity(result);
    }

    internal static string? WithdrawalError(string value, bool usesCard)
    {
        if (usesCard)
            return value.Length == 4 && value.All(char.IsAsciiDigit) ? null : "Enter the card's last four digits.";
        return value.Any(char.IsLetter) && !value.Any(char.IsDigit)
            ? null : "Enter a bank nickname without card digits.";
    }

    internal List<Card> Cards() => Read("""
        SELECT payment_method_id,wallet_id,card_label,provider,last_four,status,daily_limit,
               online_enabled,international_enabled,expires_on
        FROM dbo.payment_methods WHERE user_id=@user AND card_label IS NOT NULL AND status<>'closed'
        ORDER BY payment_method_id
        """, User.Id, r => new Card(r.GetInt32(0),r.GetInt32(1),r.GetString(2),r.GetString(3),
            r.GetString(4),r.GetString(5),r.GetDecimal(6),r.GetBoolean(7),r.GetBoolean(8),r.GetDateTime(9)));

    internal int Issue(int wallet, string label, string type, decimal limit)
    {
        if (label.Trim().Length is 0 or > 50 || type is not ("Virtual" or "Physical") ||
            limit < 0 || limit > 1000000 || decimal.Round(limit,2)!=limit)
            throw new ArgumentException("Enter a card label and a limit from 0 to 1,000,000 with up to two decimals.");
        return Run(db =>
        {
            using var cmd = Query(db, """
                INSERT dbo.payment_methods(user_id,wallet_id,card_label,provider,last_four,daily_limit,expires_on)
                OUTPUT inserted.payment_method_id
                SELECT @user,wallet_id,@label,@type,@digits,@limit,DATEADD(year,3,GETUTCDATE())
                FROM dbo.wallets WITH (UPDLOCK) WHERE wallet_id=@wallet AND user_id=@user AND status='Active'
                """,("@user",User.Id),("@wallet",wallet),("@label",label.Trim()),("@type",type),
                ("@digits",RandomNumberGenerator.GetInt32(10000).ToString("D4")),("@limit",limit));
            return cmd.ExecuteScalar() as int? ?? throw new ArgumentException("Wallet unavailable.");
        });
    }

    internal void CloseCard(int cardId) => Run(db =>
    {
        using var cmd = Query(db, """
            UPDATE dbo.payment_methods SET status='closed'
            WHERE user_id=@user AND payment_method_id=@id AND card_label IS NOT NULL
              AND status IN ('active','frozen')
            """, ("@user", User.Id), ("@id", cardId));
        if (cmd.ExecuteNonQuery() != 1) throw new ArgumentException("This card is already closed or unavailable.");
        return cardId;
    });

    internal void UpdateCard(Card card) => Run(db =>
    {
        if (card.Limit < 0 || card.Limit > 1000000 || decimal.Round(card.Limit,2)!=card.Limit ||
            card.Status is not ("active" or "frozen")) throw new ArgumentException("Invalid card settings.");
        using var cmd = Query(db, """
            UPDATE dbo.payment_methods SET status=@status,daily_limit=@limit,
                online_enabled=@online,international_enabled=@international
            WHERE user_id=@user AND payment_method_id=@id AND card_label IS NOT NULL
              AND status IN ('active','frozen')
            """,("@status",card.Status),("@limit",card.Limit),("@online",card.Online),
            ("@international",card.International),("@user",User.Id),("@id",card.Id));
        if (cmd.ExecuteNonQuery()!=1) throw new ArgumentException("Card unavailable.");
        return card.Id;
    });
}
