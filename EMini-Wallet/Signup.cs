using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EMini_Wallet
{

    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
            btnTogglePin_Click.BringToFront();
            btnTogglePin_Click1.BringToFront();
        }

        private bool isPinVisible = false;

        private void btnTogglePin_Click_Click(object sender, EventArgs e)
        {
            isPinVisible = !isPinVisible;

            // Show or hide the PIN
            stxtconfirmpin.PasswordChar = isPinVisible ? '\0' : '•';

            // Swap icon between eye (61550) and eye-slash (61552)
            btnTogglePin_Click.Symbol = isPinVisible ? 61552 : 61550;
        }

        private void uiSymbolButton1_Click(object sender, EventArgs e)
        {
            isPinVisible = !isPinVisible;

            // Show or hide the PIN
            stxtpin.PasswordChar = isPinVisible ? '\0' : '•';

            // Swap icon between eye (61550) and eye-slash (61552)
            btnTogglePin_Click.Symbol = isPinVisible ? 61552 : 61550;
        }

        private void stxtconfirmpin_TextChanged(object sender, EventArgs e)
        {

        }

        private void stxtpin_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void uiPanel4_Click(object sender, EventArgs e)
        {

        }
    }
}
