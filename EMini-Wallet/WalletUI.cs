using Microsoft.Data.SqlClient;
using Sunny.UI;

namespace EMini_Wallet;

internal static class WalletUI
{
    internal const string HiddenBalance = "••••••";

    internal static void AddBalanceToggle(Control parent, Rectangle bounds, WalletPreferences preferences,
        Action<bool> display)
    {
        var toggle = new UIButton
        {
            Name = "ToggleBalance", Bounds = bounds, Font = new Font("Segoe UI Semibold", 10),
            FillColor = Color.White, ForeColor = Color.FromArgb(28, 53, 94),
            RectColor = Color.Gainsboro, Radius = 12, Cursor = Cursors.Hand
        };
        void UpdateDisplay()
        {
            bool hidden = preferences.Current.HideBalances;
            string action = hidden ? "Show" : "Hide";
            toggle.AccessibleName = action + " balances";
            toggle.Text = bounds.Width >= 120 ? toggle.AccessibleName : action;
            display(hidden);
        }
        toggle.Click += (_, _) =>
        {
            var current = preferences.Current;
            try { preferences.Save(current with { HideBalances = !current.HideBalances }); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(parent, "Could not change balance visibility on this device.", "PayPocket");
            }
        };
        preferences.Changed += UpdateDisplay;
        toggle.Disposed += (_, _) => preferences.Changed -= UpdateDisplay;
        parent.Controls.Add(toggle);
        UpdateDisplay();
    }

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

    internal static void Watch(Form page, WalletPreferences preferences, Action refresh, Action<bool>? themeChanged = null)
    {
        var timer = new System.Windows.Forms.Timer();
        void ApplyPreferences()
        {
            timer.Interval = preferences.Current.RefreshSeconds * 1000;
            bool dark = preferences.Current.DarkMode;
            if (dark == WalletTheme.IsDark(page)) return;
            WalletTheme.Apply(page, dark);
            themeChanged?.Invoke(dark);
        }
        page.Load += (_, _) => ApplyPreferences();
        preferences.Changed += ApplyPreferences;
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
        page.Disposed += (_, _) =>
        {
            preferences.Changed -= ApplyPreferences;
            timer.Dispose();
        };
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
                while (store.NextNotification() is { } transaction)
                    ReceiptForm.Open(page, transaction);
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
        uiLabel4.Width = txtBankAccount.Width;
        var cards = store.Cards();
        List<Card> linked = new();
        bool Available(Card card) => card.Status == "active" && card.Expiry.Date >= DateTime.UtcNow.Date;
        void ShowCards()
        {
            int wallet = WalletUI.Pick(cboWallet, wallets);
            linked = cards.Where(c => c.WalletId == wallet).OrderByDescending(Available).ToList();
            cboCard.Enabled = linked.Count > 0;
            txtBankAccount.Clear();
            txtBankAccount.Watermark = linked.Count == 0 ? "e.g. ABA Bank" : "Enter four digits";
            if (linked.Count == 0)
                WalletUI.Fill(cboCard, ["Direct wallet withdrawal"]);
            else
                WalletUI.Fill(cboCard, linked.Select(c => $"••{c.Digits}  {c.Label}"));
            CheckCard();
        }
        void CheckCard()
        {
            var card = linked.ElementAtOrDefault(cboCard.SelectedIndex);
            bool usable = linked.Count == 0 || (card != null && Available(card));
            lblCard.Text = usable ? "Linked card" :
                card?.Status == "frozen" ? "Card frozen. Unfreeze it or choose another." :
                "Choose an active, unexpired card.";
            bool dark = store.Preferences.Current.DarkMode;
            var text = dark ? WalletTheme.Text : Color.Black;
            var warning = dark ? WalletTheme.Error : Color.Firebrick;
            lblCard.ForeColor = usable ? text : warning;
            var value = Bank_Account.Trim();
            var error = WalletStore.WithdrawalError(value, linked.Count > 0);
            if (error == null && card != null && value != card.Digits)
                error = cards.Any(c => c.Digits == value && c.Status == "frozen")
                    ? "Those digits belong to a frozen card."
                    : "Digits must match the selected card.";
            btnConfirm_Click.Enabled = usable && error == null;
            bool showError = value.Length > 0 && error != null && (card == null || value.Length >= 4);
            uiLabel4.Text = showError ? error : linked.Count == 0 ? "Bank nickname" : "Last four digits of selected card";
            uiLabel4.ForeColor = showError ? warning : text;
        }
        WalletUI.Fill(cboWallet, wallets.Select(w => w.Caption), selected);
        ShowCards();
        cboWallet.SelectedIndexChanged += (_, _) => ShowCards();
        cboCard.SelectedIndexChanged += (_, _) => CheckCard();
        txtBankAccount.TextChanged += (_, _) => CheckCard();
        return () =>
        {
            var card = linked.ElementAtOrDefault(cboCard.SelectedIndex);
            store.Move(WalletUI.Pick(cboWallet,wallets),"Withdraw",Amount,Bank_Account,Note,card?.Id);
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
