using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EMini_Wallet
{
    public partial class CardFrm : Form
    {
        public CardFrm()
        {
            InitializeComponent();
        }
        private void NewCardFrm_Load(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void pnlVirtualCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCreateCard_Click(object sender, EventArgs e)
        {
            using var card = new Createcard();
            DialogHelper.ShowWithDim(this, card);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //using var card = new Createcard();
            //DialogHelper.ShowWithDim(this, card);
        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void CreateCard_BTN_Click(object sender, EventArgs e)
        {
            using (var dialog = new Createcard())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    string last4 = _rng.Next(1000, 9999).ToString();

                    var newCard = new CardControl();
                    newCard.SetCardData(
                        dialog.CardHolder,
                        dialog.CardType,
                        dialog.SelectedWallet,
                        last4
                    );

                    flowCards.Controls.Add(newCard);
                    flowCards.ScrollControlIntoView(newCard);
                }
            }
        }

        private readonly Random _rng = new Random();

        private void flowCards_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}
