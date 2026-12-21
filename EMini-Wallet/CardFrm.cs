namespace EMini_Wallet;

public partial class CardFrm : Form, IPage
{
    private readonly ComboBox selector = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button save = new() { Text = "Save settings" };
    private List<Card> cards = new();
    private List<Wallet> wallets = new();
    private WalletStore store = null!;
    private Card? Selected => cards.ElementAtOrDefault(selector.SelectedIndex);

    public CardFrm() => InitializeComponent();

    void IPage.Connect(Navigation navigation)
    {
        store = navigation.Store;
        navigation.ConnectMenu(uiButton1, uiButton2, uiButton3, uiButton4, uiButton12);
        selector.SelectedIndexChanged += (_, _) => Display();
        FreezeCardBtn.Click += (_, _) =>
        {
            if (Selected is Card card)
                Change(card with { Status = card.Status == "active" ? "frozen" : "active" });
        };
        Showdetail_btn.Click += (_, _) =>
        {
            if (Selected is Card c)
                MessageBox.Show(this, $"{c.Label} · {c.Type} •{c.Digits}\n{Linked(c)?.Caption}\nExpires {c.Expiry:MM/yy}\nDemo card · No CVV or full card number.");
        };
        save.Click += (_, _) =>
        {
            if (Selected is not Card c) return;
            if (!decimal.TryParse(DailySpendtxt.Text,System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.CurrentCulture,out var limit))
            {
                MessageBox.Show(this,"Enter a valid daily limit.");
                return;
            }
            Change(c with { Limit = limit, Online = OnlinePayment_ToggleBtn.Toggled,
                International = International_PaymentToggle.Toggled });
        };
        WalletUI.Watch(this, () => Reload());
    }

    private Wallet? Linked(Card c) => wallets.Find(w => w.Id == c.WalletId);

    private void Change(Card updated)
    {
        if (WalletUI.Try(this, () => store.UpdateCard(updated)))
            WalletUI.Try(this, () => Reload(updated.Id));
    }

    private void NewCardFrm_Load(object sender, EventArgs e)
    {
        uiAvatar1.Visible = roundedPanel1.Visible = false;
        label2.Text = "Demo cards · Select a card or create one.";
        CreateCardBtn.Left = 890;
        selector.SetBounds(640,132,350,32);
        save.SetBounds(640,186,150,38);
        save.Enabled = false;
        pnlMain.Controls.Add(selector);
        pnlMain.Controls.Add(save);
        Dailyspend_trackbar.Visible = false;
        DailySpendtxt.SetBounds(315,374,160,30);
        uiTextBox1.ReadOnly = uiTextBox2.ReadOnly = true;
        uiTextBox2.Text = "—";
    }

    private void Reload(int? select = null)
    {
        var latest = store.Cards();
        wallets = store.Wallets();
        if (select == null && latest.SequenceEqual(cards)) return;
        select ??= Selected?.Id;
        selector.Items.Clear();
        cards = latest;
        foreach (var card in cards) selector.Items.Add($"{card.Label} · {card.Type} •{card.Digits}");
        if (cards.Count > 0) selector.SelectedIndex = Math.Max(0,cards.FindIndex(c => c.Id == select));
        Display();
    }

    private void Display()
    {
        roundedPanel1.Visible = save.Enabled = Selected != null;
        if (Selected is not Card c) return;
        label17.Text = c.Label;
        label18.Text = c.Type.ToUpperInvariant() + " CARD";
        label16.Text = "•••• •••• •••• " + c.Digits;
        uiTextBox1.Text = c.Expiry.ToString("MM / yy");
        linkLabelEdit2.Text = Linked(c)?.Caption ?? "Wallet unavailable";
        uiLabel1.Text = c.Status;
        FreezeCardBtn.Text = c.Status == "active" ? "Freeze card" : "Unfreeze card";
        label13.Text = $"Daily limit ({Linked(c)?.Currency})";
        DailySpendtxt.Text = c.Limit.ToString("F2");
        OnlinePayment_ToggleBtn.Toggled = c.Online;
        International_PaymentToggle.Toggled = c.International;
    }

    private void btnCreateCard_Click(object sender, EventArgs e)
    {
        WalletUI.Try(this, () =>
        {
            using var dialog = new CreateCardFrm();
            dialog.Configure(store.Wallets());
            if (DialogHelper.ShowWithDim(this,dialog) == DialogResult.OK)
                Reload(dialog.Issue(store));
        });
    }
}

public partial class CreateCardFrm
{
    private List<Wallet> choices = new();

    internal void Configure(List<Wallet> wallets)
    {
        if (wallets.Count == 0) throw new ArgumentException("Create a wallet first.");
        choices = wallets;
        label2.Text = "Create a simulated card for this wallet.";
        label4.Text = "Daily limit";
        CardLabel_txt.Text = "";
        CardLabel_txt.Watermark = "Card label";
        WalletUI.Fill(LinkedWallet_cbo,wallets.Select(w => w.Caption));
        WalletUI.Fill(uiComboBox1,new[] { "Virtual", "Physical" });
        uiTextBox1.Text = "100";
        CancelBtn.Click += (_, _) => DialogResult = DialogResult.Cancel;
        IssueCardBtn.Click += (_, _) => DialogResult = DialogResult.OK;
    }

    internal int Issue(WalletStore store)
    {
        if (!decimal.TryParse(uiTextBox1.Text,System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.CurrentCulture,out var limit))
            throw new ArgumentException("Enter a valid limit.");
        return store.Issue(WalletUI.Pick(LinkedWallet_cbo, choices),CardLabel_txt.Text,uiComboBox1.Text,limit);
    }
}
