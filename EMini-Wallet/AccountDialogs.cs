using Sunny.UI;
using System.Text.Json;

namespace EMini_Wallet;

internal sealed class WalletPreferences
{
    private readonly string path;
    internal record Values(string Currency = "USD", int RefreshSeconds = 15, bool HideBalances = false);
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

internal sealed class ProfileFrm : AccountDialog
{
    internal ProfileFrm(WalletStore store) : base("Profile", "Use your name or email address to sign in to PayPocket.")
    {
        var name = Field("Full name", 0, Input("FullName", store.User.Name));
        var email = Field("Email address", 1, Input("Email", store.User.Email));
        Controls.Add(Caption($"Phone number   {store.User.Phone}", 294, 10, Color.DimGray));
        var fields = new AccountFields(this);
        fields.Add(name, AccountValidation.FullName);
        fields.Add(email, AccountValidation.Email);
        SaveButton.Click += (_, _) =>
        {
            if (WalletUI.Try(this, () =>
            {
                fields.Validate();
                store.UpdateProfile(name.Text, email.Text);
            })) DialogResult = DialogResult.OK;
        };
    }

    private static UITextBox Input(string id, string value) => new()
    {
        Name = id, Text = value, MaxLength = 50, Radius = 12, RectColor = Color.DimGray
    };
}

internal sealed class SettingsFrm : AccountDialog
{
    internal SettingsFrm(WalletStore store) : base("Settings", "Manage your device preferences and account PIN.")
    {
        var preferences = store.Preferences;
        var current = preferences.Current;
        var currency = Field("Default dashboard currency", 0, Choice("Currency"));
        WalletUI.Fill(currency, ["USD — US Dollar", "KHR — Cambodian Riel"], current.Currency == "KHR" ? 1 : 0);
        int[] seconds = [15, 30, 60];
        var refresh = Field("Refresh wallet data", 1, Choice("Refresh"));
        WalletUI.Fill(refresh, seconds.Select(s => $"Every {s} seconds"), Array.IndexOf(seconds, current.RefreshSeconds));

        Label ShowValue(UIComboBox choice)
        {
            var value = Caption(choice.SelectedItem!.ToString()!, choice.Top, 12, Color.Black);
            value.Name = choice.Name + "Value";
            value.Bounds = choice.Bounds;
            value.AccessibleName = choice.AccessibleName + ": " + value.Text;
            choice.Visible = false;
            Controls.Add(value);
            return value;
        }

        var currencyValue = ShowValue(currency);
        var refreshValue = ShowValue(refresh);
        var cancel = Controls["Cancel"]!;
        cancel.Text = "Close";
        SaveButton.Visible = false;
        var edit = Button("Edit", 260, Navy, Color.White);
        edit.Name = "Edit";
        edit.TabIndex = 4;
        edit.Click += (_, _) =>
        {
            currencyValue.Visible = refreshValue.Visible = edit.Visible = false;
            currency.Visible = refresh.Visible = SaveButton.Visible = true;
            cancel.Text = "Cancel";
            currency.Focus();
        };
        Controls.Add(edit);

        var pinStatus = Caption("Account security", 296, 10, Navy);
        pinStatus.Width = 212;
        var changePin = Button("Change PIN", 260, Color.White, Navy);
        changePin.Name = "ChangePin";
        changePin.SetBounds(260, 288, 212, 40);
        changePin.TabIndex = 2;
        cancel.TabIndex = 3;
        SaveButton.TabIndex = 4;
        changePin.Click += (_, _) =>
        {
            using var dialog = new ChangePinFrm(store);
            if (DialogHelper.ShowWithDim(this, dialog) != DialogResult.OK) return;
            pinStatus.Text = "PIN changed successfully";
            pinStatus.ForeColor = Color.SeaGreen;
        };
        Controls.AddRange([pinStatus, changePin]);
        SaveButton.Click += (_, _) =>
        {
            try
            {
                preferences.Save(preferences.Current with
                {
                    Currency = currency.SelectedIndex == 1 ? "KHR" : "USD",
                    RefreshSeconds = seconds[refresh.SelectedIndex]
                });
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Could not save settings on this device.", "PayPocket");
            }
        };
    }

    private static UIComboBox Choice(string id) => new()
    {
        Name = id, Radius = 12, RectColor = Color.DimGray, FillColor = Color.White
    };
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
