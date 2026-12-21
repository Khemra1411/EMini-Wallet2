using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMini_Wallet
{
    public partial class WalletControl : UserControl

    {
        public WalletControl()
        {
            InitializeComponent();
        }

        private void WalletControl_Load(object sender, EventArgs e)
        {

        }
        public void SetWalletData(string name, string currency, decimal balance, bool isActive = true)
        {
            lblWalletName.Text = name;
            lblCurrency.Text = currency;
            txtBalance.Text = currency switch
            {
                "KHR" => $"៛{balance:N0}",
                "EUR" => $"€{balance:N2}",
                _ => $"${balance:N2}"
            };
        }

    }
}
