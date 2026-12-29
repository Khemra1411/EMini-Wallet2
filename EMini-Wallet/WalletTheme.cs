using Sunny.UI;
using System.Runtime.CompilerServices;
using System.Windows.Forms.DataVisualization.Charting;

namespace EMini_Wallet;

internal static class WalletTheme
{
    internal static readonly Color Canvas = Color.FromArgb(15, 23, 36);
    internal static readonly Color Surface = Color.FromArgb(29, 41, 59);
    internal static readonly Color Text = Color.FromArgb(239, 244, 252);
    internal static readonly Color Muted = Color.FromArgb(177, 193, 215);
    internal static readonly Color Line = Color.FromArgb(62, 80, 105);
    internal static readonly Color Positive = Color.FromArgb(90, 224, 173);
    internal static readonly Color Error = Color.FromArgb(255, 139, 139);
    private static readonly Color Input = Color.FromArgb(40, 56, 78);

    // Remember designer colors without keeping removed wallet and card tiles alive.
    private static readonly ConditionalWeakTable<Control, List<Action>> originals = new();
    internal static bool IsDark(Control control) => originals.TryGetValue(control, out _);

    internal static void Apply(Control control, bool dark)
    {
        if (dark && !IsDark(control))
            Darken(control, originals.GetOrCreateValue(control));
        else if (!dark && originals.TryGetValue(control, out var restore))
        {
            foreach (var reset in restore) reset();
            originals.Remove(control);
        }

        if (control is not (UITextBox or UIComboBox or UIButton) && control is Form or Panel or UserControl or UIPanel)
            foreach (Control child in control.Controls) Apply(child, dark);
        control.Invalidate();
    }

    private static void Darken(Control c, List<Action> restore)
    {
        void Set(Color original, Color value, Action<Color> write)
        {
            restore.Add(() => write(original));
            write(value);
        }

        if (c is Chart or DataGridView) return;
        if (c is not ComboBox && c.BackColor.A != 0 && c.BackColor.GetBrightness() > .72f)
            Set(c.BackColor, c is Form || c.BackColor == Color.WhiteSmoke ? Canvas : Surface, v => c.BackColor = v);

        switch (c)
        {
            case UIButton button:
                if (button.FillColor.A != 0 && button.FillColor.GetBrightness() <= .72f) return;
                if (button.FillColor.A != 0)
                    Set(button.FillColor, Input, v => button.FillColor = v);
                if (button.RectColor.A != 0)
                    Set(button.RectColor, Line, v => button.RectColor = v);
                break;
            case UITextBox box:
                Set(box.FillColor, Input, v => box.FillColor = v);
                Set(box.RectColor, Muted, v => box.RectColor = v);
                break;
            case UIComboBox choice:
                Set(choice.FillColor, Input, v => choice.FillColor = v);
                Set(choice.RectColor, Muted, v => choice.RectColor = v);
                Set(choice.ItemFillColor, Input, v => choice.ItemFillColor = v);
                Set(choice.ItemForeColor, Text, v => choice.ItemForeColor = v);
                break;
            case UIPanel panel:
                if (panel.FillColor.GetBrightness() > .72f)
                    Set(panel.FillColor, panel.FillColor == Color.WhiteSmoke ? Canvas : Surface, v => panel.FillColor = v);
                if (panel.RectColor.A != 0)
                    Set(panel.RectColor, Line, v => panel.RectColor = v);
                break;
            case ComboBox:
                Set(c.BackColor, Input, v => c.BackColor = v);
                break;
            case Label or CheckBox or AlertsList:
                break;
            default:
                return;
        }
        var color = c.ForeColor;
        if (color == Color.Gold || color.GetBrightness() > .72f) return;
        var foreground = color == Color.Firebrick || color == Color.Red ? Error :
            color.G > color.R && color.G > color.B ? Positive :
            color == Color.DimGray || color == Color.Gray || color == CollectionUI.Muted ? Muted : Text;
        Set(color, foreground, v => c.ForeColor = v);
    }
}

