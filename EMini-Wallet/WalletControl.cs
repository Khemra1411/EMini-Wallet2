namespace EMini_Wallet;

public partial class WalletControl : UserControl
{
    private Wallet boundWallet = null!;
    private Action<Form> open = null!;
    private Action delete = null!;

    public WalletControl() => InitializeComponent();

    internal void DisplayBalance(bool hidden) => balance.Text = FormatBalance(boundWallet, hidden);

    internal static string FormatBalance(Wallet wallet, bool hidden) =>
        hidden ? WalletUI.HiddenBalance :
        wallet.Currency == "KHR" ? $"៛{wallet.Balance:N2}" : $"${wallet.Balance:N2}";

    internal void Bind(Wallet wallet, bool hidden, Action<Form> open, Action delete, bool primary = false)
    {
        this.open = open;
        this.delete = delete;
        boundWallet = wallet;
        if (primary)
        {
            walletName.Name = "uiLabel1";
            balance.Name = "uiTextBox1";
        }
        unit.Text = wallet.Currency;
        badge.BackColor = wallet.Currency == "KHR" ? Color.FromArgb(13, 113, 103) : CollectionUI.Navy;
        walletName.Text = wallet.Name;
        identifier.Text = primary ? $"Primary wallet   ·   {wallet.Number}" : wallet.Number;
        DisplayBalance(hidden);
    }
}
