using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EMini_Wallet
{
    public partial class CreateCardFrm : Form
    {
        public CreateCardFrm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LinkedWallet_cbo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LinkedWallet_cbo.Items.Clear();
            LinkedWallet_cbo.Items.Add("Main wallet");
            LinkedWallet_cbo.Items.Add("Savings wallet");
            LinkedWallet_cbo.SelectedIndex = 0;

        }

        private void LinkedWallet_cbo_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
        private void CreateCardFrm_Load(object? sender, EventArgs e)
        {
        }
    }
}
