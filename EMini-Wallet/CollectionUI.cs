using Sunny.UI;

namespace EMini_Wallet;

internal static class CollectionUI
{
    internal static readonly Color Navy = Color.FromArgb(28, 53, 94);
    internal static readonly Color Muted = Color.FromArgb(94, 110, 133);
    internal static readonly Color Border = Color.FromArgb(212, 222, 234);

    internal static void Header(Label title, Label description, UIButton create)
    {
        title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        title.ForeColor = Navy;
        description.Font = new Font("Segoe UI", 11);
        description.ForeColor = Muted;
        StyleButton(create, true);
    }

    internal static Label Caption(string name, string text, Rectangle bounds, float size,
        Color color, bool bold = false, ContentAlignment align = ContentAlignment.MiddleLeft) => new()
    {
        Name = name, Text = text, Bounds = bounds, ForeColor = color, BackColor = Color.Transparent,
        Font = new Font(bold ? "Segoe UI Semibold" : "Segoe UI", size),
        TextAlign = align, AutoEllipsis = true, UseMnemonic = false
    };

    internal static UIButton Button(string name, string text, Rectangle bounds, bool primary = false)
    {
        var button = new UIButton { Name = name, Text = text, Bounds = bounds };
        StyleButton(button, primary);
        return button;
    }

    private static void StyleButton(UIButton button, bool primary)
    {
        button.Font = new Font("Segoe UI Semibold", 10.5f);
        button.Cursor = Cursors.Hand;
        button.Radius = 14;
        button.FillColor = primary ? Navy : Color.White;
        button.ForeColor = primary ? Color.White : Navy;
        button.RectColor = primary ? Navy : Border;
        button.FillHoverColor = button.RectHoverColor = Color.FromArgb(44, 79, 133);
        button.FillPressColor = button.RectPressColor = Navy;
        button.ForeHoverColor = button.ForePressColor = Color.White;
    }
}
