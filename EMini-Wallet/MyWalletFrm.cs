using System.Drawing.Drawing2D;

namespace EMini_Wallet;

public partial class MyWalletFrm : Form, IPage
{
    private WalletStore store = null!;
    private List<Wallet> wallets = new();
    private bool hideBalances;

    public MyWalletFrm()
    {
        InitializeComponent();
        CollectionUI.Header(label2, label3, AddWallet_Btn);
        mainWallet.Font = flowWallets.Font = Font;
    }

    private void SetRoundedCorners(int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        var r = new Rectangle(0, 0, this.Width, this.Height);

        path.AddArc(r.X, r.Y, d, d, 180, 90);                      // top-left
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);              // top-right
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);       // bottom-right
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);              // bottom-left
        path.CloseFigure();

        this.Region = new Region(path);
    }
    void IPage.Connect(Navigation navigation)
    {
        store = navigation.Store;
        WalletUI.AddBalanceToggle(uiPanel2, new Rectangle(682, 51, 160, 44), store.Preferences, hidden =>
        {
            if (hidden == hideBalances) return;
            hideBalances = hidden;
            if (wallets.Count == 0) return;
            mainWallet.DisplayBalance(hidden);
            foreach (WalletControl tile in flowWallets.Controls) tile.DisplayBalance(hidden);
        });
        navigation.ConnectMenu(uiButton7, uiButton6, uiButton5, uiButton4, uiButton12);
        AddWallet_Btn.Click += (_, _) => Open(new Addwallet());
        WalletUI.Watch(this, store.Preferences, Reload);
    }

    private void MyWalletFrm_Load(object sender, EventArgs e)
    {
        SetRoundedCorners(20);
        mainWallet.Visible = false;
    }

    private void Reload()
    {
        DisplayWallets(store.Wallets());
    }

    internal void DisplayWallets(List<Wallet> latest)
    {
        if (wallets.SequenceEqual(latest)) return;
        wallets = latest;
        while (flowWallets.Controls.Count > 0) flowWallets.Controls[0].Dispose();
        mainWallet.Visible = wallets.Count > 0;
        if (wallets.Count == 0) return;
        var main = wallets[0];
        mainWallet.Bind(main, hideBalances, dialog => Open(dialog, main.Id), () => DeleteWallet(main), primary: true);
        // Keep the oldest wallet pinned and show the newest extra wallet first.
        foreach (var wallet in wallets.Skip(1).Reverse())
        {
            var tile = new WalletControl { Margin = new Padding(0, flowWallets.Controls.Count == 0 ? 0 : 12, 0, 0) };
            tile.Bind(wallet, hideBalances, dialog => Open(dialog, wallet.Id), () => DeleteWallet(wallet));
            flowWallets.Controls.Add(tile);
            if (WalletTheme.IsDark(this)) WalletTheme.Apply(tile, true);
        }
    }
    private void DeleteWallet(Wallet wallet)
    {
        using var dialog = RemovalDialog.ForWallet(store, wallet);
        if (DialogHelper.ShowWithDim(this, dialog) == DialogResult.OK)
            WalletUI.Try(this, Reload);
    }

    private void Open(Form dialog, int? walletId = null) =>
        WalletUI.ActionDialog(this, store, dialog, Reload, walletId);

    private void uiButton8_Click_1(object sender, EventArgs e)
    {
        this.Close();
    }

    private void uiButton7_Click(object sender, EventArgs e)
    {
        //Dashboard dashboard = new Dashboard();
        //dashboard.Show();
        //this.Hide();
    }

    private void uiButton5_Click(object sender, EventArgs e)
    {
        //History history = new History();
        //history.Show();
        //this.Hide();
    }

    private void uiButton4_Click(object sender, EventArgs e)
    {
        //CardFrm cardFrm = new CardFrm();
        //cardFrm.Show();
        //this.Hide();
    }

    private void uiPanel2_Click(object sender, EventArgs e)
    {

    }
}
