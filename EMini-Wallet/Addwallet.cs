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
        public string Currency => cboCurrency.Text.Substring(0, 3);   // "USD", "KHR", "EUR"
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

            if (WalletName == "")
            {
                MessageBox.Show("Please enter a wallet name.");
                txtName.Focus();
                return;
            }

            // initial deposit is optional
            string text = txtInitial.Text.Trim();
            if (text == "")
            {
                InitialDeposit = 0;
            }
            else if (!decimal.TryParse(text.Trim(), System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.CurrentCulture, out decimal amt) || amt < 0)
            {
                MessageBox.Show("Initial deposit must be a valid amount.");
                txtInitial.Focus();
                return;
            }
            else
            {
                InitialDeposit = amt;
            }

            DialogResult = DialogResult.OK;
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
    }
}
