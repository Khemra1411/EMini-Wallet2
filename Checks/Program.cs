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
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        string suffix = Guid.NewGuid().ToString("N")[..10];
        string first = $"one{suffix}@example.com", second = $"two{suffix}@example.com";
        string phone = "01" + Random.Shared.Next(10000000,99999999);
        using (var rollback = new TransactionScope(TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted, Timeout = TimeSpan.FromMinutes(2) }))
        {
            WalletStore.Register("First " + suffix,phone,first,"0123","0123");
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
                var labels = cards.Controls.Find("lblHolder",true).Select(c => c.Text).ToHashSet();
                Check(labels.SetEquals(new[] { "Test", "Travel" }),"primary and additional card displays");
            }
            try { a.Move(source.Id,"Withdraw",1000,"","test"); throw new Exception("Overdraft accepted"); }
            catch (ArgumentException ex) when (ex.Message.StartsWith("Insufficient"))
            { Console.WriteLine("Passed: overdraft rejected"); }
            // Deliberately never complete the outer scope.
        }
        Check(Count("SELECT COUNT(*) FROM dbo.users WHERE email=@key",first)==0,"test data rolled back");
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
