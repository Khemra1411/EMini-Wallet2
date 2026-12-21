namespace EMini_Wallet;

public partial class WalletControl : UserControl
{
    public WalletControl() => InitializeComponent();

    internal static string FormatBalance(Wallet wallet) =>
        wallet.Currency == "KHR" ? $"៛{wallet.Balance:N2}" : $"${wallet.Balance:N2}";

    internal void Bind(Wallet wallet, Action<Form> open)
    {
        lblWalletName.Width = lblCurrency.Width = uiButton3.Left - lblCurrency.Left - 8;
        lblWalletName.Text = wallet.Name;
        lblCurrency.Text = $"{wallet.Currency} · {wallet.Number}";
        txtBalance.ReadOnly = true;
        txtBalance.Width = MainWallet_Panel.Width - 2 * txtBalance.Left;
        txtBalance.Text = FormatBalance(wallet);
        depositbtn.Click += (_, _) => open(new Deposit());
        uiButton2.Click += (_, _) => open(new Send());
        uiButton1.Click += (_, _) => open(new Withdraw());
    }

    private void WalletControl_Load(object sender, EventArgs e) { }
}
