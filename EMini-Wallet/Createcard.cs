namespace EMini_Wallet;

public partial class Createcard : Form
{
    private List<Wallet> wallets = new();
    private readonly decimal[] limits = { 10, 20, 50, 100 };

    public Createcard() => InitializeComponent();

    internal void Configure(List<Wallet> choices)
    {
        if (choices.Count == 0) throw new ArgumentException("Create a wallet first.");
        wallets = choices;
        uiLabel4.Text = "Card label";
        uiLabel2.Text = "Create a simulated card linked to a wallet.";
        WalletUI.Fill(Wallet_cbo, wallets.Select(w => w.Caption));
        WalletUI.Fill(cmbCardType, new[] { "Virtual", "Physical" });
        WalletUI.Fill(DailyLimit_cbo, limits.Select(n => n.ToString("0")), 3);
        Wallet_cbo.SelectedIndexChanged += (_, _) => UpdateCurrency();
        UpdateCurrency();
        Canel_btn.Click += uiButton1_Click;
    }

    private void UpdateCurrency()
    {
        if (Wallet_cbo.SelectedIndex >= 0)
            uiLabel5.Text = $"Daily limit ({wallets[Wallet_cbo.SelectedIndex].Currency})";
    }

    internal int Issue(WalletStore store) => store.Issue(WalletUI.Pick(Wallet_cbo, wallets),
        txtHolderName.Text, cmbCardType.Text, limits[DailyLimit_cbo.SelectedIndex]);

    private void Createcard_Load(object sender, EventArgs e) => UpdateCurrency();

    private void btnIssueCard_Click_1(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHolderName.Text) || Wallet_cbo.SelectedIndex < 0 ||
            cmbCardType.SelectedIndex < 0 || DailyLimit_cbo.SelectedIndex < 0)
        {
            MessageBox.Show(this, "Enter a card label and select a wallet, card type and limit.");
            return;
        }
        DialogResult = DialogResult.OK;
    }

    private void uiButton1_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Cancel;
}
