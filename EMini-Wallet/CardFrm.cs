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
                DialogHelper.ShowWithDim(this, dialog);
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

        private void Dailyspend_trackbar_ValueChanged()
        {
            int amount = Dailyspend_trackbar.Value * 100;
            DailySpendtxt.Text = $"${amount:N0}"; // Formats with comma, e.g., $1,700
        }
        private bool _isFrozen;
        private bool _detailsVisible;

        private string _cardNumberFull = "4532 8910 3341 9042";
        private string _last4 = "9042";
        private string _expiry = "08/29";
        private string _cvv = "418";

        private void WireCardActions()
        {
            FreezeCardBtn.Click += (_, _) => SetFrozen(!_isFrozen);
            Showdetail_btn.Click += (_, _) => SetDetailsVisible(!_detailsVisible);

            // Start masked and unfrozen
            SetFrozen(false);
            SetDetailsVisible(false);
        }

        public void SetCardData(
            string holder,
            string cardType,
            string wallet,
            string last4,
            string fullNumber = null,
            string expiry = "08/29",
            string cvv = "418")
        {
            _last4 = string.IsNullOrWhiteSpace(last4) ? "9042" : last4.Trim();
            _cardNumberFull = string.IsNullOrWhiteSpace(fullNumber)
                ? $"4532 8910 3341 {_last4}"
                : fullNumber.Trim();
            _expiry = string.IsNullOrWhiteSpace(expiry) ? "08/29" : expiry.Trim();
            _cvv = string.IsNullOrWhiteSpace(cvv) ? "418" : cvv.Trim();

            lblType.Text = $"{(cardType ?? "VIRTUAL").Trim().ToUpperInvariant()} CARD";
            lblHolder.Text = string.IsNullOrWhiteSpace(holder) ? "Cardholder" : holder.Trim();
            lblWallet.Text = string.IsNullOrWhiteSpace(wallet) ? "Main Wallet (USD)" : wallet.Trim();


            RefreshCardNumberAndCvv();
        }

        private void SetFrozen(bool frozen)
        {
            _isFrozen = frozen;

            // Match the screenshot: gray card surface + Frozen pill + Unfreeze card label
            CardPanel.BackColor = _isFrozen
                ? Color.FromArgb(148, 152, 156)
                : Color.FromArgb(24, 57, 86);

            //if (lblFrozenBadge != null)
            //    lblFrozenBadge.Visible = _isFrozen;

            //FreezeCardBtn.Text = _isFrozen ? "Unfreeze card" : "Freeze card";

            // Optional: block spending changes while frozen (remove if you want UI to stay editable)
            Dailyspend_trackbar.Enabled = !_isFrozen;
            DailySpendtxt.Enabled = !_isFrozen;
        }

        private void SetDetailsVisible(bool visible)
        {
            _detailsVisible = visible;
            Showdetail_btn.Text = _detailsVisible ? "Hide details" : "Show details";
            RefreshCardNumberAndCvv();
        }

        private void RefreshCardNumberAndCvv()
        {
            lblnum.Text = _detailsVisible
                ? _cardNumberFull
                : $"•••• •••• •••• {_last4}";

            lblcvv.Text = _detailsVisible ? _cvv : "***";
            labelexpire.Text = _expiry;
        }

        private void FreezeCardBtn_Click(object sender, EventArgs e)
        {
            SetFrozen(!_isFrozen);

        }

        private void Showdetail_btn_Click(object sender, EventArgs e)
        {
            RefreshCardNumberAndCvv();

        }

        private void txtExpiry_TextChanged(object sender, EventArgs e)
        {

        }
    }

}

  