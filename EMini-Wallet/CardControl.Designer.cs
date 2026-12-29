using EMini_Wallet.Customcontrol;
using Sunny.UI;
using static EMini_Wallet.CollectionUI;

namespace EMini_Wallet;

partial class CardControl
{
    private readonly RoundedPanel face = new() { Name = "CardPanel", Bounds = new(20, 20, 340, 194), BackColor = Navy };
    private readonly Label type = Caption("lblType", "", new(20, 12, 200, 24), 9, Color.Gold, true);
    private readonly Label status = Caption("CardStatus", "", new(216, 12, 104, 24), 9, Color.White, true, ContentAlignment.MiddleRight);
    private readonly Label holder = Caption("lblHolder", "", new(20, 36, 300, 32), 15, Color.White, true);
    private readonly Label number = Caption("lblNumber", "", new(20, 77, 310, 38), 17, Color.White, true);
    private readonly Label linkedWallet = Caption("lblWallet", "", new(20, 149, 228, 28), 10, Color.White, true);
    private readonly Label expiry = Caption("labelexpire", "", new(255, 149, 65, 28), 10, Color.White, true, ContentAlignment.MiddleRight);
    private readonly UIButton freeze = Button("FreezeCardBtn", "Freeze card", new(809, 32, 159, 42));
    private readonly UITextBox limit = new()
    {
        Name = "DailySpendtxt", AccessibleName = "Daily spending limit", Bounds = new(566, 125, 120, 36),
        Font = new Font("Segoe UI Semibold", 11), ForeColor = Navy, Radius = 12, RectColor = Border, Padding = new Padding(6)
    };
    private readonly ReaLTaiizor.Controls.DungeonTrackBar slider = new()
    {
        Name = "Dailyspend_trackbar", AccessibleName = "Daily spending limit", Bounds = new(390, 179, 384, 24),
        Maximum = 10, Minimum = 0, FillBackColor = Color.SteelBlue, EmptyBackColor = Border,
        ThumbBackColor = Color.White, ThumbBorderColor = Color.SteelBlue, DrawValueString = false
    };
    private readonly UISwitch online = Toggle("OnlinePayment_ToggleBtn", "Online payments", 28);
    private readonly UISwitch international = Toggle("International_PaymentToggle", "International payments", 76);

    private static UISwitch Toggle(string name, string caption, int y) => new()
    {
        Name = name, AccessibleName = caption, Bounds = new(716, y, 58, 28),
        ActiveText = "", InActiveText = "", ActiveColor = Color.SeaGreen,
        InActiveColor = Color.SlateGray, Cursor = Cursors.Hand
    };

    private void InitializeComponent()
    {
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7, 15);
        Size = new Size(992, 234);
        BackColor = Color.Transparent;
        Margin = Padding.Empty;
        var row = new RoundedPanel { Name = "roundedPanel1", BackColor = Color.White, Dock = DockStyle.Fill };
        face.Paint += DrawPattern;
        face.Controls.AddRange([type, status, holder, number, linkedWallet, expiry,
            Caption("WalletLabel", "LINKED WALLET", new(20, 130, 195, 20), 8, Color.Gainsboro, true),
            Caption("ExpiryLabel", "EXPIRES", new(241, 130, 79, 20), 8, Color.Gainsboro, true, ContentAlignment.MiddleRight)]);
        var details = Button("Showdetail_btn", "Show details", new(809, 96, 159, 42));
        var apply = Button("SaveCard", "Save", new(696, 125, 78, 36), true);
        var divider = new Panel { Bounds = new(791, 24, 1, 186), BackColor = Border };
        row.Controls.AddRange([face, online, international, limit, apply, slider, divider, freeze, details,
            Caption("OnlineLabel", "Online payments", new(390, 25, 300, 32), 11, Navy, true),
            Caption("InternationalLabel", "International payments", new(390, 73, 300, 32), 11, Navy, true),
            Caption("LimitLabel", "Daily spending limit", new(390, 125, 174, 36), 11, Navy, true)]);
        RemovalDialog.AddButton(row, "CloseCard", "Close card", new(809, 160, 159, 42), () => close(card));
        Controls.Add(row);
        apply.Click += (_, _) => Apply();
        details.Click += (_, _) => Details();
        freeze.Click += (_, _) => save(card with { Status = card.Status == "active" ? "frozen" : "active" });
        slider.ValueChanged += () => limit.Text = (slider.Value * 100).ToString();
    }
}
