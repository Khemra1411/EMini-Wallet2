using Sunny.UI;
using System.Text.Json;

namespace EMini_Wallet;

internal sealed class WalletPreferences
{
    private readonly string path;
    internal record Values(string Currency = "USD", int RefreshSeconds = 15, bool HideBalances = false,
        bool DarkMode = false);
    internal Values Current { get; private set; } = new();
    internal event Action? Changed;

    internal WalletPreferences(int userId) : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PayPocket", $"preferences-{userId}.json")) { }

    internal WalletPreferences(string path)
    {
        this.path = path;
        try
        {
            if (File.Exists(path) && JsonSerializer.Deserialize<Values>(File.ReadAllText(path))
                is { Currency: "USD" or "KHR", RefreshSeconds: 15 or 30 or 60 } saved)
                Current = saved;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Unavailable local preferences should not prevent sign-in.
        }
    }

    internal void Save(Values values)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(values));
        Current = values;
        Changed?.Invoke();
    }
}

internal abstract class AccountDialog : Form
{
    protected static readonly Color Navy = Color.FromArgb(28, 53, 94);
    protected readonly UIButton SaveButton;

    protected AccountDialog(string title, string description)
    {
        Text = title;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        BackColor = Color.White;
        ClientSize = new Size(504, 422);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; };

        var header = new Panel { BackColor = Navy, Bounds = new Rectangle(0, 0, 504, 96) };
        header.Controls.Add(new Panel { BackColor = Color.Gold, Bounds = new Rectangle(0, 92, 504, 4) });
        header.Controls.Add(Caption(title, 12, 18, Color.White));
        header.Controls.Add(Caption(description, 51, 10, Color.WhiteSmoke));
        Controls.Add(header);

        var cancel = Button("Cancel", 32, Color.White, Navy);
        cancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        SaveButton = Button("Save changes", 260, Navy, Color.White);
        Controls.AddRange([cancel, SaveButton]);
    }

    protected static UIButton Button(string text, int x, Color fill, Color fore) => new()
    {
        Name = text == "Cancel" ? "Cancel" : "SaveChanges", Text = text, Bounds = new Rectangle(x, 346, 212, 46),
        Radius = 16, Font = new Font("Segoe UI Semibold", 11), Cursor = Cursors.Hand,
        FillColor = fill, ForeColor = fore, RectColor = Color.Gainsboro,
        FillHoverColor = Color.Gold, FillPressColor = Color.Gold,
        ForeHoverColor = Navy, ForePressColor = Navy, RectHoverColor = Color.Gold, RectPressColor = Color.Gold,
        TabIndex = x == 32 ? 2 : 3
    };

    protected static Label Caption(string text, int y, float size, Color color) => new()
    {
        Text = text, ForeColor = color, Font = new Font("Segoe UI Semibold", size),
        Bounds = new Rectangle(32, y, 440, size > 12 ? 38 : 26),
        TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, AutoEllipsis = true
    };

    protected T Field<T>(string label, int index, T input, int spacing = 88) where T : Control
    {
        int y = 112 + index * spacing;
        Controls.Add(Caption(label, y, 10, Navy));
        input.AccessibleName = label;
        input.TabIndex = index;
        input.Font = new Font("Segoe UI", 12);
        input.SetBounds(32, y + 28, 440, 42);
        Controls.Add(input);
        return input;
    }
}

internal sealed class ChangePinFrm : AccountDialog
{
    internal ChangePinFrm(WalletStore store) : base("Change PIN", "Verify your current PIN first, then choose a new 4–6 digit PIN.")
    {
        var current = Field("Current PIN", 0, PinInput("CurrentPin"), 76);
        var next = Field("New PIN", 1, PinInput("NewPin"), 76);
        var confirm = Field("Confirm new PIN", 2, PinInput("ConfirmPin"), 76);
        next.Enabled = confirm.Enabled = false;
        AccountFields.RestrictPin(current);
        var fields = new AccountFields(this);
        fields.AddPin(next, confirm);
        Controls["Cancel"]!.TabIndex = 3;
        SaveButton.TabIndex = 4;
        SaveButton.Text = "Verify PIN";
        Action<string, string>? change = null;
        SaveButton.Click += (_, _) =>
        {
            if (change == null)
            {
                bool verified = WalletUI.Try(this, () => change = store.BeginPinChange(current.Text));
                current.Clear();
                if (!verified)
                {
                    current.Focus();
                    return;
                }
                current.Enabled = false;
                current.Watermark = "Verified";
                next.Enabled = confirm.Enabled = true;
                SaveButton.Text = "Change PIN";
                next.Focus();
                return;
            }
            if (WalletUI.Try(this, () =>
            {
                fields.Validate();
                change(next.Text, confirm.Text);
            })) DialogResult = DialogResult.OK;
        };
    }

    private static UITextBox PinInput(string name) => new()
    {
        Name = name, PasswordChar = '•', Radius = 12, RectColor = Color.DimGray
    };
}
