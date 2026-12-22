using Microsoft.Data.SqlClient;
using Sunny.UI;

namespace EMini_Wallet;

internal static class WalletUI
{
    internal static bool Try(Form owner, Action action)
    {
        try { action(); return true; }
        catch (ArgumentException ex) { MessageBox.Show(owner, ex.Message, "PayPocket"); }
        catch (SqlException ex)
        {
            MessageBox.Show(owner, ex.Number switch
            {
                2601 or 2627 => "That phone number or email is already registered.",
                8115 => "The amount exceeds the wallet balance limit.",
                _ => $"SQL Server error {ex.Number}. Check the connection and refresh before retrying."
            }, "PayPocket");
        }
        catch (System.Transactions.TransactionException)
        {
            MessageBox.Show(owner, "Could not confirm the transaction. Refresh before retrying.");
        }
        return false;
    }

    internal static void Watch(Form page, Action refresh)
    {
        var timer = new System.Windows.Forms.Timer { Interval = 15000 };
        bool busy = false;
        void Reload()
        {
            if (busy || !page.Enabled) return;
            busy = true;
            timer.Stop();
            if (Try(page, refresh) && !page.IsDisposed) timer.Start();
            busy = false;
        }
        page.Shown += (_, _) => Reload();
        page.KeyPreview = true;
        page.KeyDown += (_, e) => { if (e.KeyCode == Keys.F5) Reload(); };
        timer.Tick += (_, _) => { if (Form.ActiveForm == page) Reload(); };
        page.Disposed += (_, _) => timer.Dispose();
    }

    internal static void Fill(UIComboBox box, IEnumerable<string> choices, int index = 0)
    {
        box.Items.Clear();
        box.Watermark = "";
        box.DropDownStyle = UIDropDownStyle.DropDownList;
        foreach (var choice in choices) box.Items.Add(choice);
        if (box.Items.Count > 0) box.SelectedIndex = Math.Clamp(index,0,box.Items.Count-1);
    }

    internal static void ActionDialog(Form page, WalletStore store, Form dialog, Action refresh, int? walletId = null, string? currency = null)
    {
        using (dialog)
        {
            bool saved = false;
            Try(page, () =>
            {
                var wallets = store.Wallets();
                int selected = walletId.HasValue ? wallets.FindIndex(w => w.Id == walletId) : 0;
                if (selected < 0) throw new ArgumentException("Wallet unavailable. Refresh and select another wallet.");
                if (currency != null && dialog is not Addwallet)
                {
                    selected = wallets.FindIndex(w => w.Currency == currency);
                    if (selected < 0) throw new ArgumentException($"Create a {currency} wallet first.");
                }
                if (wallets.Count == 0 && dialog is not Addwallet)
                    throw new ArgumentException("Create a wallet first.");
                Action save = dialog switch
                {
                    Deposit d => d.Configure(store, wallets, selected),
                    Send s => s.Configure(store, wallets, selected),
                    Withdraw w => w.Configure(store, wallets, selected),
                    Addwallet a => a.Configure(store, currency),
                    _ => throw new ArgumentException("Unknown action.")
                };
                if (DialogHelper.ShowWithDim(page, dialog) != DialogResult.OK) return;
                save();
                saved = true;
            });
            if (saved)
            {
                Try(page, refresh);
                if (dialog is Addwallet { InitialDeposit: 0 })
                    MessageBox.Show(page, "Wallet created.", "PayPocket");
                while (store.NextNotification() is { } notice)
                {
                    string action = notice.Type == "Withdraw" ? "Withdrawal" : notice.Type;
                    MessageBox.Show(page, $"{action} completed for {notice.Amount:N2} {notice.Currency}.", "PayPocket");
                }
            }
        }
    }

    internal static int Pick(UIComboBox box, List<Wallet> wallets)
    {
        if (box.SelectedIndex < 0 || box.SelectedIndex >= wallets.Count)
            throw new ArgumentException("Select a wallet.");
        return wallets[box.SelectedIndex].Id;
    }
}

public partial class Deposit
{
    internal Action Configure(WalletStore store, List<Wallet> wallets, int selected)
    {
        uiLabel2.Text = "Demo deposit · No bank funds are moved.";
        var cards = store.Cards().Where(c => c.Status == "active" && c.Expiry >= DateTime.Today).ToList();
        WalletUI.Fill(cboWallet, wallets.Select(w => w.Caption), selected);
        List<Card> linked = new();
        void Methods()
        {
            linked = cards.Where(c => c.WalletId == WalletUI.Pick(cboWallet,wallets)).ToList();
            WalletUI.Fill(cboMethod, linked.Select(c => $"{c.Label} •{c.Digits}").Prepend("Bank Transfer"));
        }
        Methods();
        cboWallet.SelectedIndexChanged += (_, _) => Methods();
        return () =>
        {
            int? method = cboMethod.SelectedIndex > 0 ? linked[cboMethod.SelectedIndex-1].Id : null;
            store.Move(WalletUI.Pick(cboWallet,wallets),"Deposit",Amount,"", $"{Method} · {Note}",method);
        };
    }
}

public partial class Withdraw
{
    internal Action Configure(WalletStore store, List<Wallet> wallets, int selected)
    {
        uiLabel2.Text = "Demo withdrawal · No bank funds are moved.";
        uiLabel4.Text = "Bank nickname or last four digits";
        WalletUI.Fill(cboWallet, wallets.Select(w => w.Caption), selected);
        return () =>
        {
            if (string.IsNullOrWhiteSpace(Bank_Account)) throw new ArgumentException("Enter a bank nickname.");
            store.Move(WalletUI.Pick(cboWallet,wallets),"Withdraw",Amount,"", $"{Bank_Account.Trim()} · {Note}");
        };
    }
}

public partial class Send
{
    internal Action Configure(WalletStore store, List<Wallet> wallets, int selected)
    {
        uiLabel4.Text = "Wallet number, email or phone";
        txtRecipient.Watermark = "Use a wallet number for an exact match";
        WalletUI.Fill(cboWallet, wallets.Select(w => w.Caption), selected);
        return () => store.Move(WalletUI.Pick(cboWallet,wallets),"Transfer",Amount,Recipient,Note);
    }
}

public partial class Addwallet
{
    internal Action Configure(WalletStore store, string? currency = null)
    {
        uiLabel3.Text = "Currency";
        btnConfirm_Click.Text = "Create wallet";
        uiLabel2.Text = "Optional opening deposits are simulated.";
        WalletUI.Fill(cboCurrency, new[] { "USD — US Dollar", "KHR — Cambodian Riel" }, currency == "KHR" ? 1 : 0);
        return () => store.AddWallet(WalletName,Currency,InitialDeposit);
    }
}
