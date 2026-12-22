using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EMini_Wallet
{
    public partial class Addwallet : Form
    {
        public string WalletName => txtName.Text.Trim();

        public string Currency
        {
            get
            {
                string raw = (cboCurrency.SelectedItem?.ToString() ?? cboCurrency.Text ?? "").Trim();
                if (raw.Length >= 3)
                    return raw.Substring(0, 3).ToUpperInvariant();

                return "USD";
            }
        }
        public decimal InitialDeposit { get; private set; }
        public Addwallet()
        {
            InitializeComponent();
            SetRoundedCorners(20);
        }
        private void SetRoundedCorners(int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            var r = new Rectangle(0, 0, this.Width, this.Height);

            path.AddArc(r.X, r.Y, d, d, 180, 90);                      // top-left
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);              // top-right
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);       // bottom-right
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);              // bottom-left
            path.CloseFigure();

            this.Region = new Region(path);
        }

        private void btnConfirm_Click_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(WalletName))
            {
                MessageBox.Show(this, "Please enter a wallet name.", "Missing info",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            string text = txtInitial.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                InitialDeposit = 0m;
            }
            else if (!decimal.TryParse(text, System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.CurrentCulture, out decimal amt) || amt < 0)
            {
                MessageBox.Show(this, "Initial deposit must be a valid amount.", "Invalid amount",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInitial.Focus();
                return;
            }
            else
            {
                InitialDeposit = amt;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Addwallet_Load(object sender, EventArgs e)
        {

        }
    }
}
