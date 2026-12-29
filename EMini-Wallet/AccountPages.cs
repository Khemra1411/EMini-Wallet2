using EMini_Wallet.Customcontrol;
using Sunny.UI;
using System.ComponentModel;

namespace EMini_Wallet;

internal abstract class AccountPage : Form, IPage
{
    protected static readonly Color Navy = Color.FromArgb(28, 53, 94);
    protected readonly Panel Details = new RoundedPanel { BackColor = Color.White, Bounds = new(292, 132, 610, 454) };
    protected readonly Panel Info = new RoundedPanel { BackColor = Color.White, Bounds = new(926, 132, 381, 228) };
    private readonly List<(Control Input, Label Summary)> fields = new();

    protected AccountPage(string title, string description, string section)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.None;
        AutoScaleDimensions = new SizeF(7, 15);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1347, 637);
        BackColor = Color.WhiteSmoke;
        Controls.AddRange([Details, Info]);
        Caption(this, title, 292, 30, 800, 22);
        Caption(this, description, 292, 79, 900, 11, Color.DimGray);
        Caption(Details, section, 32, 22, 540, 15);
        var close = Button("Close", "×", 1290, 12, 36, false);
        close.AccessibleName = "Close PayPocket";
        close.Font = new Font("Segoe UI", 16);
        close.Click += (_, _) => Close();
        Controls.Add(close);
    }

    void IPage.Connect(Navigation navigation)
    {
        var sidebar = new Panel { Bounds = new(0, 0, 252, 637), BackColor = Navy };
        Controls.Add(sidebar);
        var resources = new ComponentResourceManager(typeof(Dashboard));
        sidebar.Controls.Add(new RoundedPictureBox
        {
            Bounds = new(25, 47, 46, 46), CornerRadius = 8, SizeMode = PictureBoxSizeMode.StretchImage,
            Image = (Image?)resources.GetObject("roundedPictureBox1.Image")
        });
        Caption(sidebar, "PayPocket", 72, 49, 174, 16, Color.Gold);
        UIButton Menu(string title, int y)
        {
            var button = Navigation.MenuButton(title, new(0, y, 252, 40));
            sidebar.Controls.Add(button);
            return button;
        }
        navigation.ConnectMenu(Menu("Dashboard", 134), Menu("My Wallet", 194), Menu("History", 254),
            Menu("Card", 314), Menu("Log out", 552));

        var store = navigation.Store;
        Build(store);
        var edit = Button("Edit", "Edit", 412, 378, 166);
        var cancel = Button("Cancel", "Cancel", 232, 378, 166, false);
        var save = Button("SaveChanges", "Save changes", 412, 378, 166);
        var status = Caption(Details, "", 32, 386, 195, 10, Color.SeaGreen);
        Details.Controls.AddRange([edit, cancel, save]);

        void SetEditing(bool editing, string message = "")
        {
            if (!editing) ResetFields(store);
            foreach (var (input, summary) in fields)
            {
                summary.Text = input is CheckBox toggle ? (toggle.Checked ? "On" : "Off") : input.Text;
                summary.AccessibleName = input.AccessibleName + ": " + summary.Text;
                summary.Visible = !editing;
                input.Visible = editing;
            }
            status.Text = message;
            edit.Visible = !editing;
            cancel.Visible = save.Visible = editing;
            if (editing) fields[0].Input.Focus();
        }
        edit.Click += (_, _) => SetEditing(true);
        cancel.Click += (_, _) => SetEditing(false);
        save.Click += (_, _) =>
        {
            if (!Save(store)) return;
            WalletTheme.Apply(this, store.Preferences.Current.DarkMode);
            SetEditing(false, "Changes saved");
        };
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape && cancel.Visible) SetEditing(false); };
        SetEditing(false);
        if (store.Preferences.Current.DarkMode) WalletTheme.Apply(this, true);
    }

    protected abstract void Build(WalletStore store);
    protected abstract void ResetFields(WalletStore store);
    protected abstract bool Save(WalletStore store);

    protected void Field(string label, Control input)
    {
        int y = 78 + fields.Count * 94;
        Caption(Details, label, 32, y, 546, 10, Color.DimGray);
        input.AccessibleName = label;
        input.Font = new Font("Segoe UI", 12);
        input.SetBounds(32, y + 30, 546, 42);
        Details.Controls.Add(input);
        var summary = Caption(Details, "", 32, y + 30, 546, 12);
        summary.Name = input.Name + "Value";
        fields.Add((input, summary));
    }

    protected static Label Caption(Control parent, string text, int x, int y, int width, float size, Color? color = null)
    {
        var label = new Label
        {
            Text = text, Bounds = new(x, y, width, size >= 20 ? 46 : size >= 12 ? 40 : 27),
            Font = new Font("Segoe UI Semibold", size), ForeColor = color ?? Navy,
            TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, AutoEllipsis = true
        };
        parent.Controls.Add(label);
        return label;
    }

    protected static UIButton Button(string name, string text, int x, int y, int width, bool primary = true) => new()
    {
        Name = name, Text = text, Bounds = new(x, y, width, 44), Radius = 15,
        Font = new Font("Segoe UI Semibold", 11), Cursor = Cursors.Hand,
        FillColor = primary ? Navy : Color.White, ForeColor = primary ? Color.White : Navy,
        RectColor = Color.Gainsboro, FillHoverColor = Color.Gold, FillPressColor = Color.Gold,
        ForeHoverColor = Navy, ForePressColor = Navy, RectHoverColor = Color.Gold, RectPressColor = Color.Gold
    };
}

internal sealed class ProfileFrm : AccountPage
{
    private readonly UITextBox fullName = Input("FullName");
    private readonly UITextBox email = Input("Email");
    private readonly AccountFields validation;

    public ProfileFrm() : base("Profile", "Use your name or email address to sign in to PayPocket.", "Personal details")
    {
        validation = new AccountFields(this);
        validation.Add(fullName, AccountValidation.FullName);
        validation.Add(email, AccountValidation.Email);
    }

    protected override void Build(WalletStore store)
    {
        Field("Full name", fullName);
        Field("Email address", email);
        Caption(Info, "Phone number", 28, 22, 325, 15);
        Caption(Info, store.User.Phone, 28, 78, 325, 12);
        Caption(Info, "You can also sign in with this number.", 28, 130, 325, 10, Color.DimGray);
    }

    protected override void ResetFields(WalletStore store)
    {
        fullName.Text = store.User.Name;
        email.Text = store.User.Email;
    }

    protected override bool Save(WalletStore store) => WalletUI.Try(this, () =>
    {
        validation.Validate();
        store.UpdateProfile(fullName.Text, email.Text);
    });

    private static UITextBox Input(string name) => new()
    {
        Name = name, MaxLength = 50, Radius = 12, RectColor = Color.DimGray
    };
}

internal sealed class SettingsFrm : AccountPage
{
    private readonly UIComboBox currency = Choice("Currency");
    private readonly UIComboBox refresh = Choice("Refresh");
    private readonly CheckBox darkMode = new() { Name = "DarkMode", Text = "Enable dark mode", Cursor = Cursors.Hand };
    private static readonly int[] Seconds = [15, 30, 60];

    public SettingsFrm() : base("Settings", "Manage your device preferences and account PIN.", "Preferences") { }

    protected override void Build(WalletStore store)
    {
        Field("Default dashboard currency", currency);
        Field("Refresh wallet data", refresh);
        Field("Dark mode", darkMode);
        WalletUI.Fill(currency, ["USD — US Dollar", "KHR — Cambodian Riel"]);
        WalletUI.Fill(refresh, Seconds.Select(s => $"Every {s} seconds"));
        Caption(Info, "Account security", 28, 22, 325, 15);
        var status = Caption(Info, "Verify your current PIN to change it.", 28, 78, 325, 10, Color.DimGray);
        var changePin = Button("ChangePin", "Change PIN", 28, 142, 325, false);
        Info.Controls.Add(changePin);
        changePin.Click += (_, _) =>
        {
            using var dialog = new ChangePinFrm(store);
            if (DialogHelper.ShowWithDim(this, dialog) == DialogResult.OK)
                status.Text = "PIN changed successfully";
        };
    }

    protected override void ResetFields(WalletStore store)
    {
        var current = store.Preferences.Current;
        currency.SelectedIndex = current.Currency == "KHR" ? 1 : 0;
        refresh.SelectedIndex = Array.IndexOf(Seconds, current.RefreshSeconds);
        darkMode.Checked = current.DarkMode;
    }

    protected override bool Save(WalletStore store)
    {
        try
        {
            store.Preferences.Save(store.Preferences.Current with
            {
                Currency = currency.SelectedIndex == 1 ? "KHR" : "USD",
                RefreshSeconds = Seconds[refresh.SelectedIndex],
                DarkMode = darkMode.Checked
            });
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Could not save settings on this device.", "PayPocket");
            return false;
        }
    }

    private static UIComboBox Choice(string name) => new()
    {
        Name = name, Radius = 12, RectColor = Color.DimGray, FillColor = Color.White
    };
}
