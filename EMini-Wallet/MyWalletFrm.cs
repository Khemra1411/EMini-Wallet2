namespace EMini_Wallet;

public partial class MyWalletFrm : Form, IPage
{
    private WalletStore store = null!;
    private List<Wallet> wallets = new();

    public MyWalletFrm() => InitializeComponent();

    void IPage.Connect(Navigation navigation)
    {
        store = navigation.Store;
        navigation.ConnectMenu(uiButton7, uiButton6, uiButton5, uiButton4, uiButton12);
        uiButton1.Click += (_, _) => Open(new Withdraw(), wallets[0].Id);
        WalletUI.Watch(this, Reload);
    }

    private void MyWalletFrm_Load(object sender, EventArgs e)
    {
        label3.Text = "Manage the wallets linked to your account.";
        MainWallet_Panel.Visible = false;
        uiTextBox1.ReadOnly = true;
        uiTextBox1.Width = MainWallet_Panel.Width - 2 * uiTextBox1.Left;
        uiLabel1.Width = uiLabel2.Width = uiButton3.Left - uiLabel2.Left - 8;
        flowWallets.AutoScroll = true;
    }

    private void Reload()
    {
        var latest = store.Wallets();
        if (wallets.SequenceEqual(latest)) return;
        wallets = latest;
        while (flowWallets.Controls.Count > 0) flowWallets.Controls[0].Dispose();
        MainWallet_Panel.Visible = wallets.Count > 0;
        if (wallets.Count == 0) return;
        var main = wallets[0];
        uiLabel1.Text = main.Name;
        uiLabel2.Text = $"{main.Currency} · {main.Number}";
        uiTextBox1.Text = WalletControl.FormatBalance(main);
        foreach (var wallet in wallets.Skip(1))
        {
            var tile = new WalletControl { Margin = Padding.Empty };
            tile.Bind(wallet, dialog => Open(dialog, wallet.Id));
            flowWallets.Controls.Add(tile);
        }
    }

    private void Open(Form dialog, int? walletId = null) =>
        WalletUI.ActionDialog(this, store, dialog, Reload, walletId);

    private void depositbtn_Click(object sender, EventArgs e) => Open(new Deposit(), wallets[0].Id);
    private void uiButton2_Click(object sender, EventArgs e) => Open(new Send(), wallets[0].Id);
    private void uiButton8_Click(object sender, EventArgs e) => Open(new Addwallet());
}
