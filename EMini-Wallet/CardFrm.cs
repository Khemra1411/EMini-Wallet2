using System.Drawing.Drawing2D;

namespace EMini_Wallet;

public partial class CardFrm : Form, IPage
{
    private List<Card> cards = new();
    private List<Wallet> wallets = new();
    private WalletStore store = null!;
    private readonly Customcontrol.RoundedPanel empty = new()
    {
        Name = "EmptyCards", Bounds = new(40, 122, 992, 234), BackColor = Color.White, Visible = false
    };

    public CardFrm()
    {
        InitializeComponent();
        CollectionUI.Header(bigLabel1, label2, CreateCard_BTN);
        label2.Text = "Manage payment options and spending limits.";
        empty.Controls.Add(CollectionUI.Caption("EmptyHeading", "No cards yet", new(0, 72, 992, 40),
            17, CollectionUI.Navy, true, ContentAlignment.MiddleCenter));
        empty.Controls.Add(CollectionUI.Caption("EmptyHint", "Choose Create card to link a new card to one of your wallets.",
            new(0, 119, 992, 32), 11, CollectionUI.Muted, false, ContentAlignment.MiddleCenter));
        pnlMain.Controls.Add(empty);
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
        navigation.ConnectMenu(uiButton1, uiButton2, uiButton3, uiButton4, uiButton12);
        WalletUI.Watch(this, store.Preferences, Reload);
    }

    private void NewCardFrm_Load(object sender, EventArgs e)
    {
        SetRoundedCorners(20);
        mainCard.Visible = false;
        flowCards.AutoScroll = true;
        flowCards.WrapContents = false;
        flowCards.FlowDirection = FlowDirection.TopDown;
    }

    private void Reload()
    {
        DisplayCards(store.Cards(), store.Wallets());
    }

    internal void DisplayCards(List<Card> latest, List<Wallet> linked)
    {
        empty.Visible = latest.Count == 0;
        if (latest.SequenceEqual(cards) && linked.SequenceEqual(wallets)) return;
        cards = latest;
        wallets = linked;
        while (flowCards.Controls.Count > 0) flowCards.Controls[0].Dispose();
        mainCard.Visible = cards.Count > 0;
        if (cards.Count == 0) return;

        Dictionary<int, Wallet> walletsById = wallets.ToDictionary(w => w.Id);
        var card = cards[0];
        mainCard.Bind(card, walletsById.GetValueOrDefault(card.WalletId), Change, CloseCard);

        foreach (var extra in cards.Skip(1))
        {
            var tile = new CardControl { Margin = new Padding(0, flowCards.Controls.Count == 0 ? 0 : 16, 0, 0) };
            tile.Bind(extra, walletsById.GetValueOrDefault(extra.WalletId), Change, CloseCard);
            flowCards.Controls.Add(tile);
            if (WalletTheme.IsDark(this)) WalletTheme.Apply(tile, true);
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
