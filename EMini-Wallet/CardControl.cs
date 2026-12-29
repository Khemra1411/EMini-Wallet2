using System.Drawing.Drawing2D;

namespace EMini_Wallet;

public partial class CardControl : UserControl
{
    private Action<Card> save = null!;
    private Action<Card> close = null!;
    private Card card = null!;
    private Wallet? wallet;

    public CardControl() => InitializeComponent();

    private void DrawPattern(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.FromArgb(28, Color.White), 1.5f);
        for (int i = 0; i < 12; i++)
            g.DrawEllipse(pen, face.Width * (0.45f + i * .035f), -face.Height * .75f, face.Width, face.Height * 2.4f);
    }

    internal void Bind(Card data, Wallet? linked, Action<Card> save, Action<Card> close)
    {
        card = data;
        wallet = linked;
        this.save = save;
        this.close = close;
        bool frozen = card.Status == "frozen";
        holder.Text = card.Label;
        linkedWallet.Text = wallet == null ? "Wallet unavailable" : $"{wallet.Name} ({wallet.Currency})";
        type.Text = card.Type.ToUpperInvariant() + " CARD";
        number.Text = "••••   ••••   ••••   " + card.Digits;
        expiry.Text = card.Expiry.ToString("MM/yy");
        status.Text = frozen ? "Frozen" : "Active";
        freeze.Text = frozen ? "Unfreeze card" : "Freeze card";
        face.BackColor = frozen ? Color.FromArgb(76, 91, 112) : CollectionUI.Navy;
        online.Active = card.Online;
        international.Active = card.International;
        slider.Value = (int)Math.Clamp(card.Limit / 100, 0, slider.Maximum);
        limit.Text = card.Limit.ToString("F2");
    }

    private void Details() => MessageBox.Show(FindForm(),
        $"{card.Label} · {card.Type} •{card.Digits}\n{wallet?.Caption}\nExpires {card.Expiry:MM/yy}\nDemo card · No CVV or full card number.");

    private void Apply()
    {
        if (!decimal.TryParse(limit.Text, System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.CurrentCulture, out var amount))
        {
            MessageBox.Show(FindForm(), "Enter a valid daily limit.");
            return;
        }
        save(card with { Limit = amount, Online = online.Active, International = international.Active });
    }
}
