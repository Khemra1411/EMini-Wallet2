namespace EMini_Wallet;

public partial class WalletControl : UserControl
{
    public WalletControl() => InitializeComponent();

    private Wallet boundWallet = null!;

    internal void DisplayBalance(bool hidden) => txtBalance.Text = FormatBalance(boundWallet, hidden);

    internal static string FormatBalance(Wallet wallet, bool hidden) =>
        hidden ? WalletUI.HiddenBalance :
        wallet.Currency == "KHR" ? $"៛{wallet.Balance:N2}" : $"${wallet.Balance:N2}";

    internal static void AddDeleteButton(Control panel, Control withdraw, Control deposit, Action delete)
    {
        int left = withdraw.Right + deposit.Left / 2;
        RemovalDialog.AddButton(panel, "DeleteWallet", "Delete wallet",
            new Rectangle(left, withdraw.Top, panel.Width - deposit.Left - left, withdraw.Height), delete);
    }

    internal void Bind(Wallet wallet, bool hidden, Action<Form> open, Action delete)
    {
        lblWalletName.Width = lblCurrency.Width = uiButton3.Left - lblCurrency.Left - 8;
        lblWalletName.Text = wallet.Name;
        lblCurrency.Text = $"{wallet.Currency} · {wallet.Number}";
        txtBalance.ReadOnly = true;
        txtBalance.Width = MainWallet_Panel.Width - 2 * txtBalance.Left;
        boundWallet = wallet;
        DisplayBalance(hidden);
        depositbtn.Click += (_, _) => open(new Deposit());
        uiButton2.Click += (_, _) => open(new Send());
        uiButton1.Click += (_, _) => open(new Withdraw());
        AddDeleteButton(MainWallet_Panel, uiButton1, depositbtn, delete);
    }

    private void WalletControl_Load(object sender, EventArgs e) { }
}
