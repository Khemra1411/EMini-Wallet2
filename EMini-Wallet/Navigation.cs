namespace EMini_Wallet;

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


    internal void ConnectMenu(Control dashboard, Control wallet, Control history,
        Control cards, Control logout)
    {
        dashboard.Click += (_, _) => Open<Dashboard>();
        wallet.Click += (_, _) => Open<MyWalletFrm>();
        history.Click += (_, _) => Open<History>();
        cards.Click += (_, _) => Open<CardFrm>();
        logout.Click += (_, _) =>
        {
            using var dialog = new LogOutFrm();
            dialog.ConnectButtons();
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
        Lbtnlogin.Click += (_, _) => WalletUI.Try(this, () => navigation.SignIn(ltxtname.Text, ltxtpin.Text));
    }
}

public partial class Signup : IPage
{
    void IPage.Connect(Navigation navigation)
    {
        uiLabel8.Visible = false;
        uiLabel7.Top = 5;
        var email = new Sunny.UI.UITextBox
        {
            Bounds = new Rectangle(stxtname.Left, uiLabel7.Bottom + 4, stxtname.Width, stxtname.Height),
            Watermark = "Email address", Font = stxtname.Font, MaxLength = 50, TabIndex = 0
        };
        uiPanel4.Controls.Add(email);
        email.BringToFront();
        btnlogin.Click += (_, _) => navigation.Open<Login>();
        sbtnsignup.Click += (_, _) => WalletUI.Try(this, () =>
        {
            WalletStore.Register(stxtname.Text, stxtphonenum.Text, email.Text, stxtpin.Text, stxtconfirmpin.Text);
            MessageBox.Show(this, "Account created with a USD wallet. Log in to continue.");
            navigation.Open<Login>();
        });
    }
}

public partial class LogOutFrm
{
    internal void ConnectButtons()
    {
        CancelBtn.Click += (_, _) => DialogResult = DialogResult.Cancel;
        LogOutBtn.Click += (_, _) => DialogResult = DialogResult.OK;
    }
}
