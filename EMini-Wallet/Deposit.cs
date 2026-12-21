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
    public partial class Deposit : Form
    {
        public decimal Amount { get; private set; }
        public string Wallet => cboWallet.Text;
        public string Method => cboMethod.Text;
        public string Note => txtNote.Text;

        public Deposit()
        {
            InitializeComponent();
            SetRoundedCorners(20);
          
        }

        private void Deposit_Load(object sender, EventArgs e)
        {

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

        private void uiButton1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {

            if (!decimal.TryParse(txtAmount.Text.Trim(), System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.CurrentCulture, out decimal amt) || amt <= 0)
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }
            Amount = amt;
            this.DialogResult = DialogResult.OK;   // closes the form
        }

        private void btnCancel_Click_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
