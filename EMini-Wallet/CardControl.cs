using ReaLTaiizor.Controls;
using Sunny.UI;

namespace EMini_Wallet;

public partial class CardControl : UserControl
{
    private CardSettings? settings;

    public CardControl() => InitializeComponent();

    internal void Bind(Card card, Wallet? wallet, Action<Card> save, Action<Card> close)
    {
        uiTextBox1.Visible = uiTextBox2.Visible = false;
        lblHolder.Text = card.Label;
        lblWallet.Text = wallet == null ? "Wallet unavailable" : $"{wallet.Name} ({wallet.Currency})";
        lblType.Text = card.Type.ToUpperInvariant() + " CARD";
        lblNumber.Text = "•••• •••• •••• " + card.Digits;
        labelexpire.Text = card.Expiry.ToString("MM/yy");
        lblcvv.Text = "—";
        settings = new CardSettings(roundedPanel1, CardPanel, FreezeCardBtn, Showdetail_btn, DailySpendtxt,
            Dailyspend_trackbar, OnlinePayment_ToggleBtn, International_PaymentToggle, save, close);
        settings.Bind(card, wallet);
        Showdetail_btn.Click += (_, _) => settings.Details();
    }

    private void FreezeCardBtn_Click(object sender, EventArgs e) => settings?.Freeze();
    private void Dailyspend_trackbar_ValueChanged_1() => settings?.Slide();
    private void roundedPanel1_Paint(object sender, PaintEventArgs e) { }
    private void CardControl_Load(object sender, EventArgs e) { }
}

// The primary card and extra card tiles use the same SQL-backed settings.
internal sealed class CardSettings
{
    private readonly Control panel, freeze;
    private readonly UITextBox limit;
    private readonly DungeonTrackBar slider;
    private readonly DungeonToggleButton online, international;
    private readonly Action<Card> save;
    private Card card = null!;
    private Wallet? wallet;

    internal CardSettings(Control parent, Control panel, Control freeze, Control details, UITextBox limit,
        DungeonTrackBar slider, DungeonToggleButton online, DungeonToggleButton international,
        Action<Card> save, Action<Card> close)
    {
        this.panel = panel;
        this.freeze = freeze;
        this.limit = limit;
        this.slider = slider;
        this.online = online;
        this.international = international;
        this.save = save;
        int gap = panel.Width / 40;
        int width = (panel.Width - 2 * gap) / 3;
        freeze.SetBounds(panel.Left, freeze.Top, width, freeze.Height);
        details.SetBounds(freeze.Right + gap, freeze.Top, width, freeze.Height);
        freeze.Font = details.Font = new Font("Segoe UI Semibold", 10);
        RemovalDialog.AddButton(parent, "CloseCard", "Close card",
            new Rectangle(details.Right + gap, freeze.Top, width, freeze.Height), () => close(card));
        var apply = new System.Windows.Forms.Button { Text = "Save", Width = 65, Height = 28,
            Top = limit.Top, Left = limit.Left - 145 };
        limit.Left -= 65;
        limit.Width += 65;
        parent.Controls.Add(apply);
        apply.BringToFront();
        apply.Click += (_, _) => Apply();
    }

    internal void Bind(Card data, Wallet? linked)
    {
        card = data;
        wallet = linked;
        bool frozen = card.Status == "frozen";
        freeze.Text = frozen ? "Unfreeze card" : "Freeze card";
        panel.BackColor = frozen ? Color.FromArgb(148,152,156) : Color.FromArgb(24,57,86);
        online.Toggled = card.Online;
        international.Toggled = card.International;
        slider.Value = (int)Math.Clamp(card.Limit / 100, 0, slider.Maximum);
        limit.Text = card.Limit.ToString("F2");
    }

    internal void Slide() => limit.Text = (slider.Value * 100).ToString();
    internal void Freeze() => save(card with { Status = card.Status == "active" ? "frozen" : "active" });
    internal void Details() => MessageBox.Show(panel.FindForm(),
        $"{card.Label} · {card.Type} •{card.Digits}\n{wallet?.Caption}\nExpires {card.Expiry:MM/yy}\nDemo card · No CVV or full card number.");

    private void Apply()
    {
        if (!decimal.TryParse(limit.Text, System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.CurrentCulture, out var amount))
        {
            MessageBox.Show(panel.FindForm(), "Enter a valid daily limit.");
            return;
        }
        save(card with { Limit = amount, Online = online.Toggled, International = international.Toggled });
    }
}
