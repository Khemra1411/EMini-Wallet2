using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EMini_Wallet
{
    public partial class MyWalletFrm : Form
    {
        public MyWalletFrm()
        {
            InitializeComponent();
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

        private void uiButton2_Click(object sender, EventArgs e)
        {

        }

        private void uiButton3_Click(object sender, EventArgs e)
        {

        }

        private void MyWalletFrm_Load(object sender, EventArgs e)
        {

        }

        private void uiButton8_Click(object sender, EventArgs e)
        {
            using (var overlay = new Form())
            {
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.BackColor = Color.Black;
                overlay.Opacity = 0.5;
                overlay.ShowInTaskbar = false;
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.Bounds = RectangleToScreen(ClientRectangle); // matches client area cleanly
                overlay.Show(this);

                using (var f = new Addwallet())
                {
                    if (f.ShowDialog(overlay) == DialogResult.OK)
                    {
                        var newWallet = new WalletControl();
                        newWallet.SetWalletData(f.WalletName, f.Currency, f.InitialDeposit);
                        flowWallets.Controls.Add(newWallet);
                    }


                }
            }
            }
        }
    }


