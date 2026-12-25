namespace EMini_Wallet;

using Sunny.UI;

internal interface IPage
{
    void Connect(Navigation navigation);
}

internal sealed class Navigation : ApplicationContext
{
    internal WalletStore Store { get; private set; } = null!;

    internal void SignIn(string key, string pin)
    {
        Store = WalletStore.Login(key, pin);
        Open<Dashboard>();
    }

    public Navigation() : this(null) { }

    internal Navigation(WalletStore? session)
    {
        Store = session!;
        MainForm = CreatePage<Login>();
    }

    private T CreatePage<T>() where T : Form, IPage, new()
    {
        var page = new T();
        page.Connect(this);
        return page;
    }

    internal void Open<T>() where T : Form, IPage, new()
    {
        var previous = MainForm;
        if (previous is T) return;

        // Move the application's close handler before closing the old window.
        var next = CreatePage<T>();
        MainForm = next;
        next.Show();
        previous?.Close();
    }


    internal void ConnectMenu(UIButton dashboard, UIButton wallet, UIButton history,
        UIButton cards, Control logout, Action? profileSaved = null, Action? settingsSaved = null)
    {
        var navy = Color.FromArgb(28, 53, 94);
        var activePage = new[] { dashboard, wallet, history, cards }
            .FirstOrDefault(item => item.FillColor.ToArgb() == Color.Gold.ToArgb());

        void Highlight(UIButton? item, bool selected)
        {
            if (item == null) return;
            item.FillColor = selected ? Color.Gold : navy;
            item.ForeColor = selected ? navy : Color.White;
            item.Refresh();
        }

        void AddItem(string title, int row, Func<Form> create, Action? saved)
        {
            var button = new UIButton
            {
                Name = title + "Button", Text = title, Font = logout.Font,
                Size = cards.Size, Location = new Point(cards.Left, cards.Top + row * (cards.Top - history.Top)),
                FillColor = navy, FillHoverColor = Color.Gold, FillPressColor = Color.Gold,
                ForeHoverColor = navy, ForePressColor = navy, Radius = 15,
                RectColor = Color.Transparent, RectHoverColor = Color.Transparent,
                RectPressColor = Color.Transparent, Cursor = Cursors.Hand
            };
            button.Click += (_, _) =>
            {
                using var dialog = create();
                try
                {
                    Highlight(activePage, false);
                    Highlight(button, true);
                    if (DialogHelper.ShowWithDim(button.FindForm()!, dialog, highlight: button) == DialogResult.OK)
                        saved?.Invoke();
                }
                finally
                {
                    Highlight(button, false);
                    Highlight(activePage, true);
                }
            };
            cards.Parent!.Controls.Add(button);
        }
        AddItem("Profile", 1, () => new ProfileFrm(Store), profileSaved);
        AddItem("Settings", 2, () => new SettingsFrm(Store), settingsSaved);
        dashboard.Click += (_, _) => Open<Dashboard>();
        wallet.Click += (_, _) => Open<MyWalletFrm>();
        history.Click += (_, _) => Open<History>();
        cards.Click += (_, _) => Open<CardFrm>();
        logout.Click += (_, _) =>
        {
            using var dialog = new LogOutFrm();
            if (DialogHelper.ShowWithDim(MainForm!, dialog) == DialogResult.OK)
            {
                Store = null!;
                Open<Login>();
            }
        };
    }
}

public partial class Login : IPage
{
    void IPage.Connect(Navigation navigation)
    {
        uiLabel9.Text = "Name, email or phone";
        ltxtname.Watermark = uiLabel9.Text;
        Lbtnsignup.Click += (_, _) => navigation.Open<Signup>();
        var fields = new AccountFields(this);
        fields.Add(ltxtname, AccountValidation.Identifier);
        fields.AddPin(ltxtpin);
        Lbtnlogin.Click += (_, _) => WalletUI.Try(this, () =>
        {
            fields.Validate();
            navigation.SignIn(ltxtname.Text, ltxtpin.Text);
        });
    }
}

public partial class Signup : IPage
{
    private readonly Sunny.UI.UITextBox email = new()
    {
        Name = "stxtemail", Watermark = "Email address", MaxLength = 50, TabIndex = 0
    };

    internal void RegisterAccount() =>
        WalletStore.Register(stxtname.Text, stxtphonenum.Text, email.Text, stxtpin.Text, stxtconfirmpin.Text);

    void IPage.Connect(Navigation navigation)
    {
        uiLabel8.Visible = false;
        uiLabel7.Top = 5;
        email.Bounds = new Rectangle(stxtname.Left, uiLabel7.Bottom + 4, stxtname.Width, stxtname.Height);
        email.Font = stxtname.Font;
        uiPanel4.Controls.Add(email);
        email.BringToFront();
        var fields = new AccountFields(this);
        fields.Add(email, AccountValidation.Email);
        fields.Add(stxtname, AccountValidation.FullName);
        fields.Add(stxtphonenum, AccountValidation.Phone);
        fields.AddPin(stxtpin, stxtconfirmpin);
        btnlogin.Click += (_, _) => navigation.Open<Login>();
        sbtnsignup.Click += (_, _) => WalletUI.Try(this, () =>
        {
            fields.Validate();
            RegisterAccount();
            MessageBox.Show(this, "Account created with a USD wallet. Log in to continue.");
            navigation.Open<Login>();
        });
    }
}
