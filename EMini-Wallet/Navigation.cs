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


    internal static UIButton MenuButton(string title, Rectangle bounds, bool active = false)
    {
        var navy = Color.FromArgb(28, 53, 94);
        return new UIButton
        {
            Name = title.Replace(" ", "") + "Button", Text = title, Bounds = bounds,
            Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold),
            FillColor = active ? Color.Gold : navy, ForeColor = active ? navy : Color.White,
            FillHoverColor = Color.Gold, FillPressColor = Color.Gold,
            ForeHoverColor = navy, ForePressColor = navy, Radius = 15,
            RectColor = Color.Transparent, RectHoverColor = Color.Transparent,
            RectPressColor = Color.Transparent, Cursor = Cursors.Hand
        };
    }

    internal void ConnectMenu(UIButton dashboard, UIButton wallet, UIButton history,
        UIButton cards, Control logout)
    {
        void AddItem<T>(string title, int row) where T : Form, IPage, new()
        {
            var bounds = cards.Bounds;
            bounds.Offset(0, row * (cards.Top - history.Top));
            var button = MenuButton(title, bounds, cards.FindForm() is T);
            button.Click += (_, _) => Open<T>();
            cards.Parent!.Controls.Add(button);
        }
        AddItem<ProfileFrm>("Profile", 1);
        AddItem<SettingsFrm>("Settings", 2);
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
    internal void RegisterAccount() =>
        WalletStore.Register(stxtname.Text, stxtphonenum.Text, stxtemail.Text, stxtpin.Text, stxtconfirmpin.Text);

    void IPage.Connect(Navigation navigation)
    {
        var fields = new AccountFields(this);
        fields.Add(stxtemail, AccountValidation.Email);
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
