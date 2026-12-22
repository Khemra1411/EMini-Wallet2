using Microsoft.Data.SqlClient;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Transactions;

namespace EMini_Wallet;

internal record Account(int Id, string Name);
internal record Wallet(int Id, string Name, string Number, string Currency, decimal Balance)
{
    public string Caption => $"{Name} ({Currency}) · {Number}";
}
internal record ActivityRow(int WalletId, string Wallet, string Currency, DateTime Date,
    string Reference, string Type, decimal Delta, string Status, string Note)
{
    public bool Posted => Status.ToLowerInvariant() is "completed" or "success";
    public string Amount => $"{Delta:+#,##0.00;-#,##0.00;0.00} {Currency}";
}
internal record Card(int Id, int WalletId, string Label, string Type, string Digits, string Status,
    decimal Limit, bool Online, bool International, DateTime Expiry);

internal record TransactionNotice(string Type, decimal Amount, string Currency);

internal sealed class WalletStore(Account account)
{
    public Account User => account;
    private readonly Queue<TransactionNotice> notifications = new();

    internal TransactionNotice? NextNotification() =>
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

    private static List<T> Read<T>(string sql, int user, Func<SqlDataReader,T> map) => Run(db =>
    {
        using var cmd = Query(db, sql, ("@user", user));
        using var reader = cmd.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read()) rows.Add(map(reader));
        return rows;
    });

    private static byte[] Derive(string pin, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(pin, salt, 600000, HashAlgorithmName.SHA256, 32);

    internal static void Register(string name, string phone, string email, string pin, string confirm)
    {
        name = name.Trim();
        phone = phone.Trim();
        email = email.Trim().ToLowerInvariant();
        if (name.Length is 0 or > 50 || !Regex.IsMatch(phone, @"^\+?[0-9]{7,15}$"))
            throw new ArgumentException("Enter a name and a phone number with 7–15 digits.");
        if (email.Length > 50 || !email.All(char.IsAscii) ||
            !MailAddress.TryCreate(email, out var address) || address.Address != email)
            throw new ArgumentException("Enter a valid email address up to 50 characters.");
        if (!Regex.IsMatch(pin, @"\A[0-9]{4,6}\z") || pin != confirm)
            throw new ArgumentException("Enter the same 4–6 digit PIN in both fields.");
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = $"v1:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(Derive(pin, salt))}";
        Run(db =>
        {
            using var cmd = Query(db, """
                INSERT dbo.users(full_name,phone_number,email,pin_hash)
                OUTPUT inserted.user_id VALUES(@name,@phone,@email,@hash)
                """, ("@name", name), ("@phone", phone), ("@email", email), ("@hash", hash));
            return InsertWallet(db, (int)cmd.ExecuteScalar()!, "Main Wallet", "USD");
        });
    }

    internal static WalletStore Login(string identifier, string pin)
    {
        var matches = Run(db =>
        {
            using var cmd = Query(db, """
                SELECT TOP (2) user_id, full_name, pin_hash FROM dbo.users
                WHERE status='Active' AND (phone_number=@key OR email=@key OR
                    (full_name=@key AND NOT EXISTS (
                        SELECT 1 FROM dbo.users WHERE phone_number=@key OR email=@key)))
                """, ("@key", identifier.Trim()));
            using var reader = cmd.ExecuteReader();
            var rows = new List<(Account User,string Hash)>();
            while (reader.Read()) rows.Add((new(reader.GetInt32(0), reader.GetString(1)), reader.GetString(2)));
            return rows;
        });
        if (matches.Count > 1)
            throw new ArgumentException("Multiple matches. Use a unique phone number or email.");
        if (matches.Count == 1 && matches[0].Hash.Split(':') is ["v1", var salt, var hash])
        {
            try
            {
                if (CryptographicOperations.FixedTimeEquals(Derive(pin, Convert.FromBase64String(salt)),
                    Convert.FromBase64String(hash))) return new(matches[0].User);
            }
            catch (FormatException) { /* Invalid stored hash. */ }
        }
        throw new ArgumentException("Incorrect login or PIN, or inactive account.");
    }

    internal List<Wallet> Wallets() => Read("""
        SELECT wallet_id,wallet_name,wallet_number,currency,balance FROM dbo.wallets
        WHERE user_id=@user AND status='Active' ORDER BY wallet_id
        """, User.Id, r => new Wallet(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetDecimal(4)));

    internal List<ActivityRow> History() => Read("""
        SELECT w.wallet_id,w.wallet_name,w.currency,t.created_at,t.reference_number,t.transaction_type,
            CASE WHEN t.sender_wallet_id=w.wallet_id THEN -t.amount ELSE t.amount END,t.status,COALESCE(t.note,'')
        FROM dbo.wallets w JOIN dbo.transactions t
          ON w.wallet_id=t.sender_wallet_id OR w.wallet_id=t.receiver_wallet_id
        WHERE w.user_id=@user ORDER BY t.created_at DESC,t.transaction_id DESC
        """, User.Id, r => new ActivityRow(r.GetInt32(0),r.GetString(1),r.GetString(2),
            DateTime.SpecifyKind(r.GetDateTime(3), DateTimeKind.Utc).ToLocalTime(),
            r.GetString(4),r.GetString(5),r.GetDecimal(6),r.GetString(7),r.GetString(8)));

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

    internal void Move(int walletId, string type, decimal amount, string recipient, string note, int? method = null)
    {
        var notice = Run(db => Post(db, walletId, type, amount, recipient.Trim(), note.Trim(), method));
        notifications.Enqueue(notice);
    }

    private TransactionNotice Post(SqlConnection db, int walletId, string type, decimal amount, string recipient,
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
        if (method.HasValue)
        {
            using var check = Query(db, """
                SELECT payment_method_id FROM dbo.payment_methods WITH (UPDLOCK)
                WHERE user_id=@user AND wallet_id=@wallet AND payment_method_id=@method AND status='active' AND expires_on>=CONVERT(date,GETUTCDATE())
                """, ("@user",User.Id),("@wallet",walletId),("@method",method));
            if (type != "Deposit" || check.ExecuteScalar() == null)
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
        return new TransactionNotice(type, amount, currency);
    }

    internal List<Card> Cards() => Read("""
        SELECT payment_method_id,wallet_id,card_label,provider,last_four,status,daily_limit,
               online_enabled,international_enabled,expires_on
        FROM dbo.payment_methods WHERE user_id=@user AND card_label IS NOT NULL ORDER BY payment_method_id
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
                FROM dbo.wallets WHERE wallet_id=@wallet AND user_id=@user AND status='Active'
                """,("@user",User.Id),("@wallet",wallet),("@label",label.Trim()),("@type",type),
                ("@digits",RandomNumberGenerator.GetInt32(10000).ToString("D4")),("@limit",limit));
            return cmd.ExecuteScalar() as int? ?? throw new ArgumentException("Wallet unavailable.");
        });
    }

    internal void UpdateCard(Card card) => Run(db =>
    {
        if (card.Limit < 0 || card.Limit > 1000000 || decimal.Round(card.Limit,2)!=card.Limit ||
            card.Status is not ("active" or "frozen")) throw new ArgumentException("Invalid card settings.");
        using var cmd = Query(db, """
            UPDATE dbo.payment_methods SET status=@status,daily_limit=@limit,
                online_enabled=@online,international_enabled=@international
            WHERE user_id=@user AND payment_method_id=@id AND card_label IS NOT NULL
            """,("@status",card.Status),("@limit",card.Limit),("@online",card.Online),
            ("@international",card.International),("@user",User.Id),("@id",card.Id));
        if (cmd.ExecuteNonQuery()!=1) throw new ArgumentException("Card unavailable.");
        return card.Id;
    });
}
