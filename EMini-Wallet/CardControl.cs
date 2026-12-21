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
    public partial class CardControl : UserControl
    {
        public CardControl()
        {
            InitializeComponent();
            Margin = new Padding(12);
            BackColor = Color.FromArgb(247, 249, 252);
            ForeColor = Color.White;
        }


        public void SetCardData(string holder, string cardType, string wallet, string last4)
        {
            lblType.Text = $"{(cardType ?? "VIRTUAL").ToUpperInvariant()} CARD";
            lblNumber.Text = $"•••• •••• •••• {last4}";
            lblHolder.Text = string.IsNullOrWhiteSpace(holder) ? "Cardholder" : holder;
            lblWallet.Text =string.IsNullOrWhiteSpace(wallet) ? "Main Wallet" : wallet;
        }

        private void CardControl_Load(object sender, EventArgs e)
        {
        }
    }
}
