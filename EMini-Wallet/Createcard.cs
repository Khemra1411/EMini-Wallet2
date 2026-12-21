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
    public partial class Createcard : Form
    {
        public string SelectedWallet { get; private set; } = string.Empty;
        public int? SelectedWalletId { get; private set; }
        public string CardHolder { get; private set; } = string.Empty;
        public string CardType { get; private set; } = "Debit";
        public string DailyLimit { get; private set; } = string.Empty;

        public Createcard()
        {
            InitializeComponent();
        }

        private void Createcard_Load(object sender, EventArgs e)
        {
            if (Wallet_cbo.Items.Count == 0)
            {
                Wallet_cbo.Items.AddRange(new object[] { "Main Wallet", "Savings", "Travel" });
                Wallet_cbo.SelectedIndex = 0;
            }

            if (cmbCardType.Items.Count == 0)
            {
                cmbCardType.Items.AddRange(new object[] { "Debit", "Credit", "Virtual" });
                cmbCardType.SelectedIndex = 0;
            }

            if (DailyLimit_cbo.Items.Count == 0)
            {
                DailyLimit_cbo.Items.AddRange(new object[] { "$500", "$1,000", "$2,500", "$5,000" });
                DailyLimit_cbo.SelectedIndex = 0;
            }
        }

        private void btnIssueCard_Click(object sender, EventArgs e)
        {
            if (Wallet_cbo.SelectedItem == null && string.IsNullOrWhiteSpace(Wallet_cbo.Text))
            {
                MessageBox.Show("Please select a wallet.", "Missing Wallet",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedWallet = Wallet_cbo.Text.Trim();
            if (Wallet_cbo.SelectedValue is int walletId)
            {
                SelectedWalletId = walletId;
            }

            string holder = txtHolderName.Text.Trim();
            CardHolder = string.IsNullOrWhiteSpace(holder) ? "Cardholder" : holder;
            CardType = cmbCardType.SelectedItem?.ToString() ?? cmbCardType.Text.Trim();
            if (string.IsNullOrWhiteSpace(CardType))
            {
                CardType = "Debit";
            }

            DailyLimit = DailyLimit_cbo.SelectedItem?.ToString() ?? DailyLimit_cbo.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnIssueCard_Click_1(object sender, EventArgs e)
        {
            if (Wallet_cbo.SelectedItem == null && string.IsNullOrWhiteSpace(Wallet_cbo.Text))
            {
                MessageBox.Show("Please select a wallet.", "Missing Wallet",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedWallet = Wallet_cbo.Text.Trim();
            if (Wallet_cbo.SelectedValue is int walletId)
            {
                SelectedWalletId = walletId;
            }

            string holder = txtHolderName.Text.Trim();
            CardHolder = string.IsNullOrWhiteSpace(holder) ? "Cardholder" : holder;
            CardType = cmbCardType.SelectedItem?.ToString() ?? cmbCardType.Text.Trim();
            if (string.IsNullOrWhiteSpace(CardType))
            {
                CardType = "Debit";
            }

            DailyLimit = DailyLimit_cbo.SelectedItem?.ToString() ?? DailyLimit_cbo.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
