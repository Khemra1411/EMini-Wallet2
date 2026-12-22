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

    private static void RunChecks()
    {
        ApplicationConfiguration.Initialize();
        CheckWalletDisplay();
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
            a.Move(source.Id,"Withdraw",10,"","demo");
            Check(b.NextNotification() == null, "notifications stay with the initiating session");
            Check(a.NextNotification() == new TransactionNotice("Deposit", 15000, "KHR") &&
                a.NextNotification() == new TransactionNotice("Deposit", 125.25m, "USD") &&
                a.NextNotification() == new TransactionNotice("Transfer", 25.25m, "USD") &&
                a.NextNotification() == new TransactionNotice("Withdraw", 10, "USD") &&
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
            using (var navigation = new Navigation(a))
            {
                using var login = navigation.MainForm!;
                using var dashboard = LoadPage<Dashboard>(navigation);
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
            try { a.Move(source.Id,"Withdraw",1000,"","test"); throw new Exception("Overdraft accepted"); }
            catch (ArgumentException ex) when (ex.Message.StartsWith("Insufficient"))
            { Console.WriteLine("Passed: overdraft rejected"); }
            Check(a.NextNotification() == null, "failed withdrawal creates no notification");
            // Deliberately never complete the outer scope.
        }
        Check(Count("SELECT COUNT(*) FROM dbo.users WHERE email=@key",first)==0,"test data rolled back");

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
        CheckRejected("frozen card deposit", (store, source) =>
        {
            var id = store.Issue(source.Id, "Test", "Virtual", 50);
            store.UpdateCard(store.Cards().Single() with { Status = "frozen" });
            return () => store.Move(source.Id, "Deposit", 1, "", "", id);
        });
    }

    private static void Click(Form form, string name)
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
        page.DisplayWallets([main, holiday, new Wallet(3, "Travel", "PP3", "USD", 20)]);
        Check(list.Controls.Count == 2 && list.VerticalScroll.Visible &&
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
