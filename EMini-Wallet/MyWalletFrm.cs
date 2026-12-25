using System.Drawing.Drawing2D;

namespace EMini_Wallet;

public partial class MyWalletFrm : Form, IPage
{
    private WalletStore store = null!;
    private List<Wallet> wallets = new();
    private bool hideBalances;

    public MyWalletFrm() => InitializeComponent();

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
        WalletUI.AddBalanceToggle(uiPanel2, new Rectangle(913, 82, 140, 32), store.Preferences, hidden =>
        {
            if (hidden == hideBalances) return;
            hideBalances = hidden;
            if (wallets.Count == 0) return;
            uiTextBox1.Text = WalletControl.FormatBalance(wallets[0], hidden);
            foreach (WalletControl tile in flowWallets.Controls) tile.DisplayBalance(hidden);
        });
        navigation.ConnectMenu(uiButton7, uiButton6, uiButton5, uiButton4, uiButton12);
        AddWallet_Btn.Click += (_, _) => Open(new Addwallet());
        depositbtn.Click += depositbtn_Click;
        uiButton2.Click += uiButton2_Click;
        uiButton1.Click += (_, _) => Open(new Withdraw(), wallets[0].Id);
        WalletControl.AddDeleteButton(MainWallet_Panel, uiButton1, depositbtn, () => DeleteWallet(wallets[0]));
        WalletUI.Watch(this, store.Preferences, Reload);
    }

    private void MyWalletFrm_Load(object sender, EventArgs e)
    {
        SetRoundedCorners(20);
        label3.Text = "Manage the wallets linked to your account.";
        MainWallet_Panel.Visible = false;
        // Match the form's scaling instead of inheriting the panel's larger font.
        flowWallets.Font = Font;
        uiTextBox1.ReadOnly = true;
        uiTextBox1.Width = MainWallet_Panel.Width - 2 * uiTextBox1.Left;
        uiLabel1.Width = uiLabel2.Width = uiButton3.Left - uiLabel2.Left - 8;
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
        MainWallet_Panel.Visible = wallets.Count > 0;
        if (wallets.Count == 0) return;
        var main = wallets[0];
        uiLabel1.Text = main.Name;
        uiLabel2.Text = $"{main.Currency} · {main.Number}";
        uiTextBox1.Text = WalletControl.FormatBalance(main, hideBalances);
        // The oldest remaining wallet occupies the main panel.
        foreach (var wallet in wallets.Skip(1).Reverse())
        {
            var tile = new WalletControl { Margin = new Padding(0, 0, 0, 6) };
            tile.Bind(wallet, hideBalances, dialog => Open(dialog, wallet.Id), () => DeleteWallet(wallet));
            flowWallets.Controls.Add(tile);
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

    private void depositbtn_Click(object? sender, EventArgs e) => Open(new Deposit(), wallets[0].Id);
    private void uiButton2_Click(object? sender, EventArgs e) => Open(new Send(), wallets[0].Id);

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
