using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EMini_Wallet
{
    public partial class Login : Form
    {
        private bool isPinVisible = false;
        public Login()
        {
            InitializeComponent();
            btnTogglePin_Click.BringToFront();
        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }
        private void Login_Load(object sender, EventArgs e)
        {
            // Code to execute when Login form loads
        }

        private void roundedPictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void uiLabel1_Click(object sender, EventArgs e)
        {

        }

        private void uiLabel2_Click(object sender, EventArgs e)
        {

        }

        private void uiLabel7_Click(object sender, EventArgs e)
        {

        }

        private void uiLabel9_Click(object sender, EventArgs e)
        {

        }

        private void ltxtpin_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiSymbolButton1_Click(object sender, EventArgs e)
        {
            isPinVisible = !isPinVisible;

            // Show or hide the PIN
            ltxtpin.PasswordChar = isPinVisible ? '\0' : '•';

            // Swap icon between eye (61550) and eye-slash (61552)
            btnTogglePin_Click.Symbol = isPinVisible ? 61552 : 61550;
        }

        private void Lbtnsignup_Click(object sender, EventArgs e)
        {
            Signup signupForm = new Signup();
            signupForm.ShowDialog();
            this.Hide();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void uiLabel4_Click(object sender, EventArgs e)
        {

        }

        private void uiPanel4_Click(object sender, EventArgs e)
        {

        }
    }
}
