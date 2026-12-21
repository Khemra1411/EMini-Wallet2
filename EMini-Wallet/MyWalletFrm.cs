using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EMini_Wallet
{
    public partial class MyWalletFrm : Form, IPage
    {
        public MyWalletFrm()
        {
            InitializeComponent();
        }

        void IPage.Connect(Navigation navigation)
        {
            navigation.ConnectMenu(dashboardbtn, Mywalletbtn, Historybtn, Cardbtn, logoutbtn);
            var store = navigation.Store;
            var selector = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = label3.Font };
            var add = new Button { Text = "Add wallet", Font = label3.Font };
            Controls.Add(selector);
            Controls.Add(add);
            List<Wallet> wallets = new();

            Load += (_, _) =>
            {
                ClientSize = new Size(1347, 637);
                SidePanel.Height = ClientSize.Height;
                logoutbtn.Top = ClientSize.Height - logoutbtn.Height - 30;
                label3.Text = "Select a wallet to view its balance and number.";
                label3.AutoSize = true;
                selector.SetBounds(uiPanel1.Left, label3.Bottom + 12, 490, 35);
                add.SetBounds(selector.Right + 14, selector.Top - 2, 132, 36);
                uiPanel1.Top = selector.Bottom + 22;
                uiPanel1.Width = Math.Max(uiPanel1.Width, 640);
                uiTextBox1.Width = uiPanel1.Width - 80;
                uiTextBox1.ReadOnly = true;
                uiLabel1.Width = uiLabel4.Left - uiLabel1.Left;
                uiLabel2.Width = uiPanel1.Width - uiLabel2.Left;
                uiPanel1.Visible = false;
            };

            void Display()
            {
                int i = selector.SelectedIndex;
                uiPanel1.Visible = i >= 0;
                if (i < 0) return;
                var wallet = wallets[i];
                uiLabel1.Text = wallet.Name;
                uiLabel2.Text = $"{wallet.Currency} · {wallet.Number}";
                uiTextBox1.Text = wallet.Balance.ToString("N2");
            }

            void Reload()
            {
                var latest = store.Wallets();
                if (wallets.SequenceEqual(latest)) return;
                var previous = selector.SelectedIndex;
                wallets = latest;
                selector.Items.Clear();
                foreach (var wallet in wallets) selector.Items.Add(wallet.Caption);
                if (wallets.Count > 0) selector.SelectedIndex = Math.Clamp(previous, 0, wallets.Count - 1);
                Display();
            }

            void Open(Form form) => WalletUI.ActionDialog(this, store, form, Reload, selector.SelectedIndex);
            selector.SelectedIndexChanged += (_, _) => Display();
            add.Click += (_, _) => Open(new Addwallet());
            depositbtn.Click += (_, _) => Open(new Deposit());
            uiButton2.Click += (_, _) => Open(new Send());
            uiButton1.Click += (_, _) => Open(new Withdraw());
            WalletUI.Watch(this, Reload);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MainPanel_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void depositbtn_Click(object sender, EventArgs e)
        {

        }

        private void MyWalletFrm_Load(object sender, EventArgs e)
        {

        }
    }
}
