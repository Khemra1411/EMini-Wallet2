using System.Drawing.Drawing2D;

namespace EMini_Wallet;

public partial class CardFrm : Form, IPage
{
    private List<Card> cards = new();
    private List<Wallet> wallets = new();
    private WalletStore store = null!;
    private CardSettings? settings;

    public CardFrm() => InitializeComponent();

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
        navigation.ConnectMenu(uiButton1, uiButton2, uiButton3, uiButton4, uiButton12);
        settings = new CardSettings(roundedPanel1, CardPanel, FreezeCardBtn, Showdetail_btn, DailySpendtxt,
            Dailyspend_trackbar, OnlinePayment_ToggleBtn, International_PaymentToggle, Change, CloseCard);
        WalletUI.Watch(this, store.Preferences, Reload);
    }

    private void NewCardFrm_Load(object sender, EventArgs e)
    {
        SetRoundedCorners(20);
        roundedPanel1.Visible = false;
        flowCards.AutoScroll = true;
        flowCards.WrapContents = false;
        flowCards.FlowDirection = FlowDirection.TopDown;
    }

    private void Reload()
    {
        var latest = store.Cards();
        var linked = store.Wallets();
        if (latest.SequenceEqual(cards) && linked.SequenceEqual(wallets)) return;
        cards = latest;
        wallets = linked;
        while (flowCards.Controls.Count > 0) flowCards.Controls[0].Dispose();
        roundedPanel1.Visible = cards.Count > 0;
        label2.Text = cards.Count == 0 ? "No open cards. Choose Create Card to add one."
            : "Manage your demo cards or create a new one.";
        if (cards.Count == 0) return;

        Dictionary<int, Wallet> walletsById = wallets.ToDictionary(w => w.Id);
        var card = cards[0];
        var wallet = walletsById.GetValueOrDefault(card.WalletId);
        lblHolder.Text = card.Label;
        lblWallet.Text = wallet == null ? "Wallet unavailable" : $"{wallet.Name} ({wallet.Currency})";
        lblType.Text = card.Type.ToUpperInvariant() + " CARD";
        lblnum.Text = "•••• •••• •••• " + card.Digits;
        labelexpire.Text = card.Expiry.ToString("MM/yy");
        lblcvv.Text = "—";
        settings!.Bind(card, wallet);

        foreach (var extra in cards.Skip(1))
        {
            var tile = new CardControl { Margin = Padding.Empty };
            tile.Bind(extra, walletsById.GetValueOrDefault(extra.WalletId), Change, CloseCard);
            flowCards.Controls.Add(tile);
        }
    }

    private void CloseCard(Card card)
    {
        using var dialog = RemovalDialog.ForCard(store, card);
        if (DialogHelper.ShowWithDim(this, dialog) == DialogResult.OK)
            WalletUI.Try(this, Reload);
    }

    private void Change(Card updated)
    {
        if (WalletUI.Try(this, () => store.UpdateCard(updated)))
            WalletUI.Try(this, Reload);
    }

    private void FreezeCardBtn_Click(object sender, EventArgs e) => settings?.Freeze();
    private void Showdetail_btn_Click(object sender, EventArgs e) => settings?.Details();
    private void Dailyspend_trackbar_ValueChanged() => settings?.Slide();

    private void CreateCard_BTN_Click(object sender, EventArgs e)
    {
        WalletUI.Try(this, () =>
        {
            using var dialog = new Createcard();
            dialog.Configure(store.Wallets());
            if (DialogHelper.ShowWithDim(this, dialog) != DialogResult.OK) return;
            dialog.Issue(store);
            Reload();
        });
    }

    private void pnlMain_Paint(object sender, PaintEventArgs e)
    {

    }

    private void uiButton5_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    private void uiPanel1_Click(object sender, EventArgs e)
    {

    }

    private void uiButton3_Click(object sender, EventArgs e)
    {
        //History history = new History();
        //history.Show();
        //this.Hide();
    }

    private void uiButton2_Click(object sender, EventArgs e)
    {
        //MyWalletFrm myWalletFrm = new MyWalletFrm();
        //myWalletFrm.Show();
        //this.Hide();
    }

    private void uiButton1_Click(object sender, EventArgs e)
    {
        //Dashboard dashboard = new Dashboard();
        //dashboard.Show();
        //this.Hide();
    }
}
