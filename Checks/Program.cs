using EMini_Wallet;
using Microsoft.Data.SqlClient;
using System.Transactions;

internal static class Program
{
    static void Check(bool passed, string name)
    {
        if (!passed) throw new Exception("Failed: " + name);
        Console.WriteLine("Passed: " + name);
    }

    static int Count(string sql, string key)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@key", key);
        return (int)command.ExecuteScalar()!;
    }

    [STAThread]
    static int Main()
    {
        try
        {
            RunChecks();
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void CheckAccountFields()
    {
        void Reject(Action submit, string expected)
        {
            try { submit(); }
            catch (ArgumentException ex) when (ex.Message == expected)
            {
                Console.WriteLine("Passed: " + expected);
                return;
            }
            throw new Exception("Expected rejection: " + expected);
        }

        Reject(() => WalletStore.Login("   ", "0123"), "Enter your name, email or phone number.");
        Reject(() => WalletStore.Login("Sam", ""), "Enter your PIN.");
        foreach (var pin in new[] { "123", "1234567", "1a23", "１２３４" })
            Reject(() => WalletStore.Login("Sam", pin), "Use 4–6 digits for your PIN.");
        Reject(() => WalletStore.Register("Sam", "01234567", "sam@example.com", "0123", "1234"),
            "The PINs do not match.");
        Check(AccountValidation.FullName("123!") != null && AccountValidation.FullName("  ") != null
            && AccountValidation.FullName(new string('a', 51)) != null
            && AccountValidation.FullName("Sok Dara") == null, "name validation");
        Check(AccountValidation.Email("bad") != null && AccountValidation.Email("  ") != null
            && AccountValidation.Email(" Sam@example.com ") == null, "email validation");
        Check(AccountValidation.Phone("+123456789012345") == null && AccountValidation.Phone("0123456") == null
            && AccountValidation.Phone("123456") != null && AccountValidation.Phone("1234567890123456") != null
            && AccountValidation.Phone("123456a") != null, "phone validation");
        using var form = new Form();
        var pinBox = new Sunny.UI.UITextBox();
        var confirm = new Sunny.UI.UITextBox();
        form.Controls.AddRange([pinBox, confirm]);
        var fields = new AccountFields(form);
        fields.AddPin(pinBox, confirm);
        Check(pinBox.MaxLength == 6 && confirm.MaxLength == 6, "PIN field limits");
        pinBox.Text = "012345";
        confirm.Text = "0123";
        Reject(fields.Validate, "The PINs do not match.");
        pinBox.Text = "0123";
        fields.Validate();

        using var signup = new Signup { ShowInTaskbar = false, Opacity = 0 };
        signup.Show();
        Control Field(string id) => signup.Controls.Find(id, true).Single();
        var email = (Sunny.UI.UITextBox)Field("stxtemail");
        var name = (Sunny.UI.UITextBox)Field("stxtname");
        var label = Field("emailLabel");
        Check(email.Visible && email.Size == name.Size && email.Left == name.Left &&
            email.FillColor == name.FillColor && email.RectColor == name.RectColor &&
            email.Radius == name.Radius && email.Padding == name.Padding && email.Font.Equals(name.Font),
            "signup email matches the full name input");
        Check(label.Visible && label.Text == "Email" && label.Left == email.Left &&
            Field("uiLabel7").Bottom <= label.Top && label.Bottom < email.Top &&
            email.Bottom < Field("uiLabel12").Top, "email label and input fit between the heading and full name");
    }

    private static void RunChecks()
    {
        ApplicationConfiguration.Initialize();
        CheckAccountFields();
        CheckWalletDisplay();
        CheckSettings();
        CheckPageThemes();
        if (Environment.GetCommandLineArgs().Contains("--theme-only")) return;
        string suffix = Guid.NewGuid().ToString("N")[..10];
        string first = $"one{suffix}@example.com", second = $"two{suffix}@example.com";
        string phone = "01" + Random.Shared.Next(10000000,99999999);
        using (var rollback = new TransactionScope(TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted, Timeout = TimeSpan.FromMinutes(2) }))
        {
            CheckSignup("First " + suffix, phone, first);
            WalletStore.Register("Second " + suffix,"02"+phone,second,"4567","4567");
            var a = WalletStore.Login(phone,"0123");
            var b = WalletStore.Login(second,"4567");
            Check(a.User.Id != b.User.Id && a.Wallets().Single().Balance == 0,"signup and login");
            try { WalletStore.Login(first,"1111"); throw new Exception("Bad PIN accepted"); }
            catch (ArgumentException) { Console.WriteLine("Passed: incorrect PIN rejected"); }
            string updated = $"new{suffix}@example.com";
            using (var profileNavigation = new Navigation(a))
            using (var profileLogin = profileNavigation.MainForm!)
            using (var profile = LoadPage<ProfileFrm>(profileNavigation))
            {
                var name = profile.Controls.Find("FullName", true).Single();
                var email = profile.Controls.Find("Email", true).Single();
                Check(name.Text == a.User.Name && email.Text == first, "profile loads account details");
                Click(profile, "Edit");
                name.Text = " Updated Name ";
                email.Text = updated.ToUpperInvariant();
                Click(profile, "SaveChanges");
                Check(profile.Visible && profile.Controls.Find("Edit", true).Single().Visible && a.User.Name == "Updated Name"
                    && a.User.Email == updated, "profile updates session");
            }
            Check(WalletStore.Login(updated, "0123").User == a.User &&
                WalletStore.Login(second, "4567").User == b.User &&
                Count("SELECT COUNT(*) FROM dbo.users WHERE email=@key", first) == 0,
                "new login email replaces old email for only the signed-in user");
            CheckPinChange(a);
            Check(WalletStore.Login(second, "4567").User == b.User, "PIN change leaves other accounts alone");
            var source = a.Wallets().Single();
            var target = b.Wallets().Single();
            a.AddWallet("Holiday","KHR",15000);
            Check(a.Wallets().Last().Balance == 15000 && b.Wallets().Count == 1,"opening deposit and isolation");
            var id = a.Issue(source.Id,"Test","Virtual",50);
            var card = a.Cards().Single();
            a.Move(source.Id,"Deposit",125.25m,"","demo",id);
            a.UpdateCard(card with { Status = "frozen", Online = true, Limit = 80 });
            Check(a.Cards().Single() is { Status:"frozen", Online:true, Limit:80 } && b.Cards().Count == 0,"card settings");
            a.Move(source.Id,"Transfer",25.25m,target.Number,"test");
            using (var frozen = new Withdraw())
            {
                frozen.Configure(a, a.Wallets(), 0);
                frozen.Controls["txtBankAccount"]!.Text = card.Digits;
                Check(!frozen.Controls["btnConfirm_Click"]!.Enabled &&
                    frozen.Controls["lblCard"]!.Text.Contains("frozen"), "frozen card disables withdrawal");
                ((Sunny.UI.UIComboBox)frozen.Controls["cboWallet"]!).SelectedIndex = 1;
                frozen.Controls["txtBankAccount"]!.Text = card.Digits;
                Check(!frozen.Controls["btnConfirm_Click"]!.Enabled, "cardless wallet rejects card digits");
                frozen.Controls["txtBankAccount"]!.Text = "demo";
                Check(frozen.Controls["btnConfirm_Click"]!.Enabled && !frozen.Controls["cboCard"]!.Enabled,
                    "cardless wallet still allows direct withdrawal");
            }
            a.UpdateCard(a.Cards().Single() with { Status = "active" });
            using (var withdraw = new Withdraw())
            {
                var submit = withdraw.Configure(a, a.Wallets(), 0);
                withdraw.Controls["txtBankAccount"]!.Text = card.Digits;
                Check(withdraw.Controls["btnConfirm_Click"]!.Enabled, "unfreezing restores withdrawal");
                withdraw.Controls["txtAmount"]!.Text = "10";
                Click(withdraw, "btnConfirm_Click");
                submit();
                Check(Count("SELECT COUNT(*) FROM dbo.transactions WHERE transaction_type='Withdraw' AND payment_method_id=@key", id.ToString()) == 1,
                    "withdrawal records selected card");
            }
            Check(b.NextNotification() == null, "notifications stay with the initiating session");
            var receipts = a.History().AsEnumerable().Reverse().ToList();
            Check(receipts.Count == 4 && receipts[0] is { Type: "Deposit", Delta: 15000, Currency: "KHR" } &&
                receipts[1] is { Type: "Deposit", Delta: 125.25m, Currency: "USD" } &&
                receipts[2] is { Type: "Transfer", Delta: -25.25m, Currency: "USD" } &&
                receipts[2].OtherWalletSuffix == target.Number[^4..] &&
                receipts[3] is { Type: "Withdraw", Delta: -10, Currency: "USD" } &&
                receipts.All(row => a.NextNotification() == row) &&
                a.NextNotification() == null, "transaction notifications dequeue once in FIFO order");
            Check(a.Wallets().First().Balance == 90 && b.Wallets().Single().Balance == 25.25m,"balances");
            Check(a.History().Count == 4 && b.History().Single().Delta == 25.25m,"history");
            Check(Count("""
                SELECT COUNT(*) FROM dbo.wallet_entries e JOIN dbo.transactions t ON t.transaction_id=e.transaction_id
                WHERE t.reference_number=@key
                """, b.History().Single().Reference) == 2,"double entry");
            using var deposit = new Deposit();
            deposit.Configure(a,a.Wallets(),0);
            using var create = new Createcard();
            create.Configure(a.Wallets());
            create.Controls.Find("txtHolderName",true).Single().Text = "Travel";
            ((Sunny.UI.UIComboBox)create.Controls.Find("Wallet_cbo",true).Single()).SelectedIndex = 1;
            int secondCard = create.Issue(a);
            Check(a.Cards().Single(c => c.Id == secondCard).WalletId == a.Wallets().Last().Id,
                "new card dialog links the selected wallet");
            using var add = new Addwallet();
            add.Configure(a);
            Check(add.Currency == "USD" && deposit.Wallet.Contains(source.Number),"dialog defaults");
            CheckBalanceVisibility(a.User);
            using (var navigation = new Navigation(a))
            {
                using var login = navigation.MainForm!;
                using var dashboard = LoadPage<Dashboard>(navigation);
                Check(dashboard.Controls.Find("ProfileButton", true).Single().Visible &&
                    dashboard.Controls.Find("SettingsButton", true).Single().Visible &&
                    dashboard.Controls.Find("uiLabel22", true).Single().Text == a.User.Name, "dashboard account menu and name");
                Check(dashboard.Controls.Find("uiLabel5",true).Single().Text == 90m.ToString("N2"),"dashboard balance");
                using var history = LoadPage<History>(navigation);
                var grid = (DataGridView)history.Controls.Find("dgvTransactions",true).Single();
                Check(grid.Rows.Count == 4,"history grid");
                history.Controls.Find("uiTextBox1",true).Single().Text = "Opening";
                Check(grid.Rows.Count == 1,"history search");
                using var wallet = LoadPage<MyWalletFrm>(navigation);
                Check(wallet.Controls.Find("uiTextBox1",true).Single().Text == "$" + 90m.ToString("N2"),"wallet balance");
                Check(wallet.Controls.Find("lblWalletName",true).Single().Text == "Holiday","additional wallet tile");
                using var cards = LoadPage<CardFrm>(navigation);
                var cardWallets = cards.Controls.Find("lblHolder", true)
                    .ToDictionary(label => label.Text, label => label.Parent!.Controls["lblWallet"]!.Text);
                Check(cardWallets.Count == 2 && cardWallets["Test"] == "Main Wallet (USD)" &&
                    cardWallets["Travel"] == "Holiday (KHR)", "each card displays its linked wallet");
                navigation.MainForm = dashboard;
                CheckLogout(navigation, dashboard);
                navigation.MainForm?.Dispose();
            }
            try { a.Move(source.Id,"Withdraw",1000,card.Digits,"test",id); throw new Exception("Overdraft accepted"); }
            catch (ArgumentException ex) when (ex.Message.StartsWith("Insufficient"))
            { Console.WriteLine("Passed: overdraft rejected"); }
            Check(a.NextNotification() == null, "failed withdrawal creates no notification");
            // Deliberately never complete the outer scope.
        }
        Check(Count("SELECT COUNT(*) FROM dbo.users WHERE phone_number=@key",phone)==0,"test data rolled back");
        CheckRemovals(phone, first);

        // A rejected operation aborts its ambient transaction. Give each case its own fixture.
        void CheckRejected(string description, Func<WalletStore, Wallet, Action> arrange)
        {
            using var rollback = new TransactionScope(TransactionScopeOption.RequiresNew,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
            WalletStore.Register("Test", phone, first, "0123", "0123");
            var store = WalletStore.Login(first, "0123");
            var source = store.Wallets().Single();
            store.Move(source.Id, "Deposit", 10, "", "");
            var operation = arrange(store, source);
            try { operation(); }
            catch (ArgumentException)
            {
                Console.WriteLine($"Passed: rejected {description}");
                return;
            }
            throw new Exception($"Unexpectedly accepted {description}");
        }

        CheckRejected("deleting the last wallet", (store, source) =>
        {
            store.Move(source.Id, "Withdraw", 10, "Bank", "");
            return () => store.DeleteWallet(source.Id);
        });
        CheckRejected("deleting a funded wallet", (store, source) =>
        {
            store.AddWallet("Other", "USD", 0);
            return () => store.DeleteWallet(source.Id);
        });
        CheckRejected("deleting a wallet with a pending transfer", (store, source) =>
        {
            store.AddWallet("Waiting", "USD", 0);
            int destination = store.Wallets().Last().Id;
            using var db = Database.CreateConnection();
            db.Open();
            using var pending = new SqlCommand("""
                INSERT dbo.transactions(reference_number,sender_wallet_id,receiver_wallet_id,transaction_type,amount,status)
                VALUES(@ref,@source,@destination,'Transfer',1,'Pending')
                """, db);
            pending.Parameters.AddWithValue("@ref", Guid.NewGuid().ToString("N"));
            pending.Parameters.AddWithValue("@source", source.Id);
            pending.Parameters.AddWithValue("@destination", destination);
            pending.ExecuteNonQuery();
            return () => store.DeleteWallet(destination);
        });
        CheckRejected("deleting a wallet with a frozen card", (store, _) =>
        {
            store.AddWallet("Other", "USD", 0);
            int wallet = store.Wallets().Last().Id;
            store.Issue(wallet, "Test", "Virtual", 50);
            store.UpdateCard(store.Cards().Single() with { Status = "frozen" });
            return () => store.DeleteWallet(wallet);
        });
        CheckRejected("reopening a closed card through stale settings", (store, source) =>
        {
            store.Issue(source.Id, "Test", "Virtual", 50);
            var card = store.Cards().Single();
            store.CloseCard(card.Id);
            return () => store.UpdateCard(card);
        });
        CheckRejected("withdrawal with a closed card", (store, source) =>
        {
            store.Issue(source.Id, "Test", "Virtual", 50);
            var card = store.Cards().Single();
            store.CloseCard(card.Id);
            return () => store.Move(source.Id, "Withdraw", 1, card.Digits, "", card.Id);
        });
        CheckRejected("transfer to a deleted wallet", (store, source) =>
        {
            store.AddWallet("Other", "USD", 0);
            var wallet = store.Wallets().Last();
            store.DeleteWallet(wallet.Id);
            return () => store.Move(source.Id, "Transfer", 1, wallet.Number, "");
        });
        CheckRejected("closing another user's card", (store, _) =>
        {
            WalletStore.Register("Other", "02" + phone, second, "4567", "4567");
            var other = WalletStore.Login(second, "4567");
            int id = other.Issue(other.Wallets().Single().Id, "Test", "Virtual", 50);
            return () => store.CloseCard(id);
        });
        CheckRejected("deleting another user's wallet", (store, _) =>
        {
            WalletStore.Register("Other", "02" + phone, second, "4567", "4567");
            var other = WalletStore.Login(second, "4567");
            other.AddWallet("Other", "USD", 0);
            int id = other.Wallets().Last().Id;
            return () => store.DeleteWallet(id);
        });
        CheckRejected("duplicate phone", (_, _) =>
            () => WalletStore.Register("Other", phone, second, "4567", "4567"));
        CheckRejected("duplicate profile email", (store, _) =>
        {
            WalletStore.Register("Other", "02" + phone, second, "4567", "4567");
            return () =>
            {
                try { store.UpdateProfile("Changed", second); }
                catch (SqlException ex) when (ex.Number is 2601 or 2627 && store.User.Email == first)
                {
                    throw new ArgumentException("Duplicate email", ex);
                }
            };
        });
        CheckRejected("duplicate email", (_, _) =>
            () => WalletStore.Register("Other", "02" + phone, first, "4567", "4567"));
        CheckRejected("another user's wallet", (store, source) =>
        {
            WalletStore.Register("Other", "02" + phone, second, "4567", "4567");
            var other = WalletStore.Login(second, "4567").Wallets().Single();
            return () => store.Move(other.Id, "Deposit", 1, "", "");
        });
        CheckRejected("same wallet transfer", (store, source) =>
            () => store.Move(source.Id, "Transfer", 1, source.Number, ""));
        CheckRejected("fractional cent", (store, source) =>
            () => store.Move(source.Id, "Deposit", 0.001m, "", ""));
        CheckRejected("cross-currency transfer", (store, source) =>
        {
            store.AddWallet("Holiday", "KHR", 0);
            var destination = store.Wallets().Last();
            return () => store.Move(source.Id, "Transfer", 1, destination.Number, "");
        });
        CheckRejected("frozen digits with another active card selected", (store, source) =>
        {
            store.Issue(source.Id, "Frozen", "Virtual", 50);
            var frozen = store.Cards().Single();
            store.UpdateCard(frozen with { Status = "frozen" });
            int activeId;
            do { activeId = store.Issue(source.Id, "Active", "Virtual", 50); }
            while (store.Cards().Single(c => c.Id == activeId).Digits == frozen.Digits);
            var dialog = new Withdraw();
            var submit = dialog.Configure(store, store.Wallets(), 0);
            ((Sunny.UI.UIComboBox)dialog.Controls["cboCard"]!).SelectedIndex = store.Cards().Count - 2;
            dialog.Controls["txtAmount"]!.Text = "1";
            dialog.Controls["txtBankAccount"]!.Text = frozen.Digits;
            Check(!dialog.Controls["btnConfirm_Click"]!.Enabled && dialog.Controls["uiLabel4"]!.Text.Contains("frozen"),
                "frozen digits block the active card in the form");
            Click(dialog, "btnConfirm_Click");
            return () => { using (dialog) submit(); };
        });
        CheckRejected("withdrawal after card frozen while dialog open", (store, source) =>
        {
            store.Issue(source.Id, "Test", "Virtual", 50);
            var dialog = new Withdraw();
            var submit = dialog.Configure(store, store.Wallets(), 0);
            dialog.Controls["txtAmount"]!.Text = "1";
            dialog.Controls["txtBankAccount"]!.Text = store.Cards().Single().Digits;
            Click(dialog, "btnConfirm_Click");
            store.UpdateCard(store.Cards().Single() with { Status = "frozen" });
            return () => { using (dialog) submit(); };
        });
        CheckRejected("withdrawal omitting a frozen card", (store, source) =>
        {
            store.Issue(source.Id, "Test", "Virtual", 50);
            store.UpdateCard(store.Cards().Single() with { Status = "frozen" });
            return () => store.Move(source.Id, "Withdraw", 1, "demo", "");
        });
        CheckRejected("frozen card deposit", (store, source) =>
        {
            var id = store.Issue(source.Id, "Test", "Virtual", 50);
            store.UpdateCard(store.Cards().Single() with { Status = "frozen" });
            return () => store.Move(source.Id, "Deposit", 1, "", "", id);
        });
    }

    private static void CheckRemovals(string phone, string email)
    {
        using var rollback = new TransactionScope(TransactionScopeOption.RequiresNew,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
        WalletStore.Register("Test", phone, email, "0123", "0123");
        var store = WalletStore.Login(email, "0123");
        var first = store.Wallets().Single();
        store.AddWallet("Keep", "USD", 0);
        store.AddWallet("Extra", "KHR", 0);
        int primary = store.Issue(first.Id, "Primary", "Virtual", 50);
        store.Move(first.Id, "Deposit", 5, "", "", primary);
        var card = store.Cards().Single();
        store.UpdateCard(card with { Status = "frozen" });
        store.Issue(store.Wallets().Last().Id, "Spare", "Physical", 50);
        using var navigation = new Navigation(store);
        using var login = navigation.MainForm!;

        static void Choose(Control parent, string button, bool confirm)
        {
            var target = parent.Controls.Find(button, true).Single();
            Check(target.Visible && target.Parent!.ClientRectangle.Contains(target.Bounds), button + " is visible");
            using var timer = new System.Windows.Forms.Timer { Interval = 60 };
            bool clicked = false;
            timer.Tick += (_, _) =>
            {
                var dialog = Application.OpenForms.OfType<RemovalDialog>().FirstOrDefault();
                if (dialog == null) return;
                if (clicked) { dialog.Close(); return; }
                clicked = true;
                Click(dialog, confirm ? "ConfirmRemoval" : "Cancel");
            };
            timer.Start();
            Click(parent, button);
            Check(clicked, button + " asks for confirmation");
        }

        using var cards = LoadPage<CardFrm>(navigation);
        var extraCard = cards.Controls.Find("flowCards", true).Single();
        Choose(extraCard, "CloseCard", false);
        Check(store.Cards().Count == 2, "cancel keeps card");
        Choose(extraCard, "CloseCard", true);
        Check(store.Cards().Single().Id == primary && extraCard.Controls.Count == 0, "close additional card");
        Choose(cards, "CloseCard", true);
        Check(store.Cards().Count == 0 && store.Wallets().First().Balance == 5 &&
            !cards.Controls.Find("roundedPanel1", true).Single().Visible, "closing frozen card preserves funds");
        store.Move(first.Id, "Withdraw", 5, "Bank", "");
        using var wallets = LoadPage<MyWalletFrm>(navigation);
        var extraWallets = wallets.Controls.Find("flowWallets", true).Single();
        Choose(extraWallets.Controls[0], "DeleteWallet", false);
        Check(store.Wallets().Count == 3, "cancel keeps wallet");
        Choose(extraWallets.Controls[0], "DeleteWallet", true);
        Check(store.Wallets().Count == 2 && extraWallets.Controls.Count == 1, "delete additional wallet");
        var main = wallets.Controls.Find("uiLabel1", true).Single(c => c.Parent!.Name == "MainWallet_Panel");
        Choose(main.Parent!, "DeleteWallet", true);
        Check(store.Wallets().Single().Name == "Keep" && main.Text == "Keep", "next wallet becomes primary");
        using var history = LoadPage<History>(navigation);
        var filter = (Sunny.UI.UIComboBox)history.Controls.Find("uiComboBox1", true).Single();
        filter.SelectedIndex = 1;
        Check(filter.Text.Contains("(deleted)") &&
            ((DataGridView)history.Controls.Find("dgvTransactions", true).Single()).Rows.Count == 2,
            "history retains transactions for the deleted wallet");
    }

    private static void Click(Control form, string name)
    {
        var click = typeof(Control).GetMethod("OnClick",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        click.Invoke(form.Controls.Find(name, true).Single(), [EventArgs.Empty]);
    }

    private static void CheckSignup(string name, string phone, string email)
    {
        using var navigation = new Navigation();
        using var login = navigation.MainForm!;
        Click(login, "Lbtnsignup");
        using var signup = (Signup)navigation.MainForm!;
        Control Field(string id) => signup.Controls.Find(id, true).Single();
        Check(Field("stxtemail").Visible && Field("sbtnsignup").Enabled, "signup opens with email and submit controls");
        Field("stxtemail").Text = email;
        Field("stxtname").Text = name;
        Field("stxtphonenum").Text = phone;
        Field("stxtpin").Text = Field("stxtconfirmpin").Text = "0123";
        signup.RegisterAccount();
        Click(signup, "btnlogin");
        using var next = navigation.MainForm!;
        Check(next is Login && signup.IsDisposed, "signup returns to login");
    }

    private static void CheckLogout(Navigation navigation, Dashboard dashboard)
    {
        var session = navigation.Store;

        void Choose(string button)
        {
            int count = 0;
            using var timer = new System.Windows.Forms.Timer { Interval = 50 };
            timer.Tick += (_, _) =>
            {
                var dialog = Application.OpenForms.OfType<LogOutFrm>().FirstOrDefault();
                if (dialog == null) return;
                if (++count == 1) Click(dialog, button);
                else dialog.Close();
            };
            timer.Start();
            Click(dashboard, "uiButton12");
            Check(count == 1, $"one logout dialog for {button}");
        }

        Choose("CancelBtn");
        Check(navigation.MainForm == dashboard && navigation.Store == session, "cancel keeps session");
        Choose("LogOutBtn");
        Check(navigation.MainForm is Login && navigation.Store == null && dashboard.IsDisposed,
            "logout clears session and returns to login");
    }

    private static void CheckPinChange(WalletStore store)
    {
        static void Reject(Action action, string description)
        {
            try { action(); }
            catch (ArgumentException) { Check(true, description); return; }
            throw new Exception("Unexpectedly accepted " + description);
        }

        Reject(() => store.BeginPinChange("1111"), "incorrect current PIN rejected");
        var stale = store.BeginPinChange("0123");
        Reject(() => stale("123", "123"), "short new PIN rejected");
        Reject(() => stale("0123", "0123"), "unchanged PIN rejected");
        Reject(() => stale("000012", "000013"), "mismatched new PIN rejected");

        using (var cancelled = new ChangePinFrm(store))
        {
            cancelled.Controls["CurrentPin"]!.Text = "0123";
            Click(cancelled, "SaveChanges");
            Click(cancelled, "Cancel");
            Check(WalletStore.Login(store.User.Email, "0123").User == store.User, "cancel preserves current PIN");
        }

        using var navigation = new Navigation(store);
        using var login = navigation.MainForm!;
        using var settings = LoadPage<SettingsFrm>(navigation);
        bool locked = false, verified = false;
        using var timer = new System.Windows.Forms.Timer { Interval = 50 };
        timer.Tick += (_, _) =>
        {
            var dialog = Application.OpenForms.OfType<ChangePinFrm>().FirstOrDefault();
            if (dialog == null) return;
            timer.Stop();
            var current = (Sunny.UI.UITextBox)dialog.Controls["CurrentPin"]!;
            var next = (Sunny.UI.UITextBox)dialog.Controls["NewPin"]!;
            var confirm = (Sunny.UI.UITextBox)dialog.Controls["ConfirmPin"]!;
            locked = current.Enabled && !next.Enabled && !confirm.Enabled &&
                new[] { current, next, confirm }.All(box => box.PasswordChar != '\0' && box.MaxLength == 6);
            current.Text = "0123";
            Click(dialog, "SaveChanges");
            verified = !current.Enabled && current.Text == "" && next.Enabled && confirm.Enabled;
            next.Text = confirm.Text = "000012";
            Click(dialog, "SaveChanges");
        };
        timer.Start();
        Click(settings, "ChangePin");
        Check(locked && verified, "Settings masks PINs and requires verification before editing");
        Reject(() => WalletStore.Login(store.User.Email, "0123"), "old PIN no longer signs in");
        Reject(() => stale("456789", "456789"), "stale PIN verification cannot overwrite a later change");
        Check(WalletStore.Login(store.User.Email, "000012").User == store.User, "new PIN preserves leading zeros");
    }

    private static void CheckBalanceVisibility(Account account)
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            var store = new WalletStore(account, new WalletPreferences(path));
            using var navigation = new Navigation(store);
            using var login = navigation.MainForm!;
            using var dashboard = LoadPage<Dashboard>(navigation);
            Click(dashboard, "ToggleBalance");
            using var wallet = LoadPage<MyWalletFrm>(navigation);
            var total = dashboard.Controls.Find("uiLabel5", true).Single();
            var main = wallet.Controls.Find("uiTextBox1", true).Single();
            var extra = wallet.Controls.Find("txtBalance", true).Single();
            Check(total.Text == WalletUI.HiddenBalance && main.Text == total.Text && extra.Text == total.Text &&
                new WalletPreferences(path).Current.HideBalances, "hidden balances persist across pages and sessions");
            using var removal = RemovalDialog.ForWallet(store, store.Wallets().First());
            Check(removal.Controls.OfType<Label>().Any(l => l.Text.Contains(WalletUI.HiddenBalance)),
                "delete confirmation masks the balance");
            Click(wallet, "ToggleBalance");
            Check(total.Text == 90m.ToString("N2") && main.Text == "$" + total.Text &&
                extra.Text != WalletUI.HiddenBalance && !new WalletPreferences(path).Current.HideBalances,
                "show restores dashboard and wallet balances");
        }
        finally { File.Delete(path); }
    }

    private static void CheckReceipts(History history, List<Wallet> wallets)
    {
        var transfer = new ActivityRow(1, "Main Wallet", "USD", new DateTime(2026, 12, 29, 15, 25, 30),
            "63b428dd4913441cb2bd47a1dbad6605", "Transfer", -120.75m, "Completed", "Dinner with friends", "4432");
        var incoming = transfer with { WalletId = 2, Wallet = "Travel savings", Delta = 120.75m, OtherWalletSuffix = "7890" };
        var pending = transfer with { Status = "Pending", Type = "Deposit", Delta = 50, OtherWalletSuffix = null };
        history.DisplayHistory(wallets, [pending, transfer, incoming]);
        var grid = (DataGridView)history.Controls.Find("dgvTransactions", true).Single();
        var button = history.Controls.Find("ViewReceipt", true).Single();
        history.Enabled = true;
        Check(!button.Enabled, "receipt action requires a selection");
        grid.Rows[0].Selected = true;
        Check(button.Text == "View details", "pending activity is labeled as details");
        history.Controls.Find("uiTextBox1", true).Single().Text = "Travel savings";
        grid.Rows[0].Selected = true;
        Check(grid.Rows.Count == 1 && Equals(grid.Rows[0].Tag, incoming) && button.Enabled && button.Text == "View receipt",
            "filtered history keeps the correct side of a transfer");
        bool opened = false;
        using var timer = new System.Windows.Forms.Timer { Interval = 60 };
        timer.Tick += (_, _) =>
        {
            var dialog = Application.OpenForms.OfType<ReceiptForm>().FirstOrDefault();
            if (dialog == null) return;
            timer.Stop();
            opened = dialog.Text == "Transaction receipt" && dialog.Controls.Find("SaveReceipt", true).Single().Visible &&
                dialog.Controls.Find("CopyReference", true).Single().Visible && WalletTheme.IsDark(dialog);
            Click(dialog, "CloseReceipt");
        };
        timer.Start();
        Click(history, "ViewReceipt");
        Check(opened, "History opens a themed receipt with copy and save actions");
        using var receipt = ReceiptImage.Render(transfer, true);
        var large = transfer with { Wallet = new string('W', 50), Note = new string('W', 255), Delta = -9999999999999999.99m };
        using var longReceipt = ReceiptImage.Render(large, false);
        using var png = new MemoryStream();
        receipt.Save(png, System.Drawing.Imaging.ImageFormat.Png);
        png.Position = 0;
        using var decoded = Image.FromStream(png);
        Check(decoded.Size == receipt.Size && longReceipt.Height > receipt.Height, "receipt PNG round trip and long note layout");
        using var demo = new ReceiptForm(large, false) { Opacity = 0, ShowInTaskbar = false };
        demo.Show();
        var viewport = (Panel)demo.Controls["ReceiptPreview"]!;
        Check(viewport.VerticalScroll.Visible && !viewport.HorizontalScroll.Visible,
            "long receipts scroll vertically without hiding the footer controls");
        using var failed = new ReceiptForm(transfer with { Status = "Failed" }, true);
        Check(failed.Text == "Transaction details", "failed transactions do not get a completed receipt");
    }

    private static void CheckPageThemes()
    {
        // Disabled pages run their Load handlers without starting SQL refreshes.
        static T LoadOffline<T>(Navigation navigation) where T : Form, IPage, new()
        {
            var page = new T { Enabled = false, ShowInTaskbar = false, Opacity = 0 };
            page.Connect(navigation);
            page.Show();
            Application.DoEvents();
            return page;
        }

        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            var store = new WalletStore(new Account(1, "Test", "test@example.com", "01234567"), new WalletPreferences(path));
            using var navigation = new Navigation(store);
            using var login = navigation.MainForm!;
            using var dashboard = LoadOffline<Dashboard>(navigation);
            store.Preferences.Save(store.Preferences.Current with { DarkMode = true });
            using var wallet = LoadOffline<MyWalletFrm>(navigation);
            List<Wallet> sample = [new(1, "Main Wallet", "PP1234567890", "USD", 3240.95m), new(2, "Travel savings", "PP9876543210", "KHR", 980000), new(3, "Everyday expenses", "PP3456789123", "USD", 420.50m)];
            wallet.DisplayWallets(sample);
            var extra = wallet.Controls.Find("txtBalance", true).First();
            using var history = LoadOffline<History>(navigation);
            CheckReceipts(history, sample);
            using var cards = LoadOffline<CardFrm>(navigation);
            var first = new Card(1, 1, "Everyday Virtual", "Virtual", "9042", "active", 500, true, false, new DateTime(2030, 8, 1));
            var second = first with { Id = 2, WalletId = 2, Label = "Travel Card", Type = "Physical", Digits = "1234", Status = "frozen" };
            cards.DisplayCards([first, second], sample);
            var list = (FlowLayoutPanel)cards.Controls.Find("flowCards", true).Single();
            Check(list.ClientRectangle.Contains(list.Controls[0].Bounds) && !list.HorizontalScroll.Visible &&
                list.Controls.Find("FreezeCardBtn", true).Single().Text == "Unfreeze card",
                "second card fits and shows its frozen state");
            cards.DisplayCards([first, second, first with { Id = 3, Label = new string('W', 50) }], sample);
            Check(list.VerticalScroll.Visible && !list.HorizontalScroll.Visible &&
                list.Controls[1].Controls.Find("lblHolder", true).Single() is Label { AutoEllipsis: true },
                "extra cards scroll vertically and long names stay inside the preview");
            cards.DisplayCards([], sample);
            Check(cards.Controls.Find("EmptyCards", true).Single().Visible && list.Controls.Count == 0,
                "empty cards page shows guidance");
            cards.DisplayCards([first, second], sample);
            using var tile = new CardControl();
            Card? saved = null;
            Card? closed = null;
            tile.Bind(first, sample[0], data => saved = data, data => closed = data);
            tile.Bind(second, sample[1], data => saved = data, data => closed = data);
            ((Sunny.UI.UISwitch)tile.Controls.Find("OnlinePayment_ToggleBtn", true).Single()).Active = false;
            ((Sunny.UI.UISwitch)tile.Controls.Find("International_PaymentToggle", true).Single()).Active = true;
            ((ReaLTaiizor.Controls.DungeonTrackBar)tile.Controls.Find("Dailyspend_trackbar", true).Single()).Value = 7;
            Click(tile, "SaveCard");
            Check(saved == (second with { Online = false, International = true, Limit = 700 }),
                "saving applies switches and limit to the current card");
            Click(tile, "FreezeCardBtn");
            Click(tile, "CloseCard");
            Check(saved == (second with { Status = "active" }) && closed == second,
                "unfreeze and close target the current card");
            var grid = (DataGridView)history.Controls.Find("dgvTransactions", true).Single();
            var chart = dashboard.Controls.Find("chart1", true).Single();
            Click(dashboard, "ProfileButton");
            using var profile = (ProfileFrm)navigation.MainForm!;
            Check(!profile.Modal && profile.Owner == null && profile.Visible &&
                ((Sunny.UI.UIButton)profile.Controls.Find("ProfileButton", true).Single()).FillColor == Color.Gold,
                "Profile opens as the active sidebar page");
            Click(profile, "Edit");
            var name = profile.Controls.Find("FullName", true).Single();
            name.Text = "New name";
            Click(profile, "Cancel");
            Check(name.Text == store.User.Name && !name.Visible, "cancel restores profile details");
            Click(profile, "SettingsButton");
            using var settings = (SettingsFrm)navigation.MainForm!;
            Check(profile.IsDisposed && !settings.Modal && settings.Visible &&
                ((Sunny.UI.UIButton)settings.Controls.Find("SettingsButton", true).Single()).FillColor == Color.Gold,
                "Settings replaces Profile as the active sidebar page");
            Check(chart.BackColor == WalletTheme.Surface && grid.BackgroundColor == WalletTheme.Surface &&
                extra.ForeColor == WalletTheme.Text && WalletTheme.IsDark(cards),
                "dark mode covers the chart, history, extra wallets and cards");
            store.Preferences.Save(store.Preferences.Current with { DarkMode = false });
            Check(chart.BackColor == Color.White && grid.BackgroundColor == Color.White &&
                extra.ForeColor == Color.Black && !WalletTheme.IsDark(cards), "open pages return to light mode");
        }
        finally { File.Delete(path); }
    }

    private static void CheckSettings()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            var preferences = new WalletPreferences(path);
            var account = new Account(1, "Test", "test@example.com", "01234567");
            using var page = new Form { BackColor = Color.White, Opacity = 0, ShowInTaskbar = false };
            var panel = new Sunny.UI.UIPanel { FillColor = Color.WhiteSmoke };
            var label = new Sunny.UI.UILabel { ForeColor = Color.Black };
            panel.Controls.Add(label);
            page.Controls.Add(panel);
            WalletUI.Watch(page, preferences, () => { });
            page.Show();
            using var navigation = new Navigation(new WalletStore(account, preferences));
            using var login = navigation.MainForm!;
            using (var settings = LoadPage<SettingsFrm>(navigation))
            {
                Check(settings.Controls.Find("CurrencyValue", true).Single().Visible && settings.Controls.Find("RefreshValue", true).Single().Visible &&
                    !settings.Controls.Find("Currency", true).Single().Visible && !settings.Controls.Find("Refresh", true).Single().Visible &&
                    !settings.Controls.Find("SaveChanges", true).Single().Visible && settings.Controls.Find("Edit", true).Single().Visible &&
                    !settings.Controls.Find("Cancel", true).Single().Visible, "settings open read-only");
                Click(settings, "Edit");
                Check(settings.Controls.Find("Currency", true).Single().Visible && settings.Controls.Find("Refresh", true).Single().Visible &&
                    settings.Controls.Find("SaveChanges", true).Single().Visible && settings.Controls.Find("Cancel", true).Single().Text == "Cancel" &&
                    !File.Exists(path), "Edit reveals preferences without saving");
                ((Sunny.UI.UIComboBox)settings.Controls.Find("Currency", true).Single()).SelectedIndex = 1;
                ((Sunny.UI.UIComboBox)settings.Controls.Find("Refresh", true).Single()).SelectedIndex = 2;
                var darkMode = (CheckBox)settings.Controls.Find("DarkMode", true).Single();
                Check(darkMode.Visible && !darkMode.Checked, "dark mode defaults off");
                darkMode.Checked = true;
                Click(settings, "SaveChanges");
                Check(settings.Visible && WalletTheme.IsDark(settings) && panel.FillColor == WalletTheme.Canvas && label.ForeColor == WalletTheme.Text,
                    "saving dark mode updates the open page");
            }
            var saved = new WalletPreferences(path);
            using var next = new Navigation(new WalletStore(account, saved));
            using var nextLogin = next.MainForm!;
            using var reopened = LoadPage<SettingsFrm>(next);
            var toggle = (CheckBox)reopened.Controls.Find("DarkMode", true).Single();
            Check(toggle.Checked && reopened.Controls.Find("DarkModeValue", true).Single().Text == "On",
                "dark mode persists across sessions");
            Check(reopened.Controls.Find("CurrencyValue", true).Single().Text == "KHR — Cambodian Riel" &&
                reopened.Controls.Find("RefreshValue", true).Single().Text == "Every 60 seconds", "summary shows saved settings");
            Click(reopened, "Edit");
            var refresh = (Sunny.UI.UIComboBox)reopened.Controls.Find("Refresh", true).Single();
            Check(refresh.SelectedIndex == 2 && ((Sunny.UI.UIComboBox)reopened.Controls.Find("Currency", true).Single()).SelectedIndex == 1,
                "saved currency and refresh interval reopen");
            refresh.SelectedIndex = 0;
            toggle.Checked = false;
            Click(reopened, "Cancel");
            Check(toggle.Checked && refresh.SelectedIndex == 2 && saved.Current.DarkMode && saved.Current.RefreshSeconds == 60 && new WalletPreferences(path).Current == saved.Current,
                "cancel discards settings");
            preferences.Save(preferences.Current with { DarkMode = false });
            Check(panel.FillColor == Color.WhiteSmoke && label.ForeColor == Color.Black,
                "switching back restores light colors");
        }
        finally { File.Delete(path); }
    }

    private static void CheckWalletDisplay()
    {
        using var page = new MyWalletFrm { ShowInTaskbar = false, Opacity = 0 };
        page.Show();
        var main = new Wallet(1, "Main", "PP1", "USD", 10);
        var holiday = new Wallet(2, "Holiday", "PP2", "KHR", 15000);
        page.DisplayWallets([main]);
        page.DisplayWallets([main, holiday]);
        var list = (FlowLayoutPanel)page.Controls.Find("flowWallets", true).Single();
        Check(list.Controls.Count == 1 && list.Controls[0].Visible &&
            list.ClientRectangle.Contains(list.Controls[0].Bounds), "first added wallet fits the list");
        page.DisplayWallets([main, holiday, new Wallet(3, "Savings", "PP3", "USD", 20), new Wallet(4, "Travel", "PP4", "USD", 30)]);
        Check(list.Controls.Count == 3 && list.VerticalScroll.Visible && !list.HorizontalScroll.Visible &&
            list.Controls[0].Controls.Find("lblWalletName", true).Single().Text == "Travel" &&
            list.ClientRectangle.Contains(list.Controls[0].Bounds), "newest wallet visible above older wallets");
    }

    private static T LoadPage<T>(Navigation navigation) where T : Form, IPage, new()
    {
        var page = new T { ShowInTaskbar = false, Opacity = 0 };
        page.Connect(navigation);
        page.Show();
        Application.DoEvents();
        return page;
    }
}
