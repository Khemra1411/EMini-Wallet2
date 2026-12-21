using System;
using System.Collections.Frozen;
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
    public partial class CardControl : UserControl
    {
        public CardControl()
        {
            InitializeComponent();
            Margin = new Padding(12);
            BackColor = Color.FromArgb(247, 249, 252);
            ForeColor = Color.White;
            InitDailyLimitSlider();
        }
        private const int LimitStepDollars = 100;
        private bool _syncingLimit;

        private void InitDailyLimitSlider()
        {
            Dailyspend_trackbar.Minimum = 0;
            Dailyspend_trackbar.Maximum = 50; // $0 to $5,000
            Dailyspend_trackbar.Value = 17;   // Starts at $1,700

            Dailyspend_trackbar.FillBackColor = Color.FromArgb(24, 57, 86);
            Dailyspend_trackbar.ThumbBackColor = Color.FromArgb(24, 57, 86);
            Dailyspend_trackbar.ThumbBorderColor = Color.FromArgb(24, 57, 86);
            Dailyspend_trackbar.EmptyBackColor = Color.FromArgb(226, 232, 240);

            Dailyspend_trackbar.ValueChanged += Dailyspend_trackbar_ValueChanged;
            DailySpendtxt.Leave += DailySpendtxt_Leave;

            SyncLimitLabelFromSlider();
        }

        private void Dailyspend_trackbar_ValueChanged()
        {
            if (_syncingLimit) return;
            SyncLimitLabelFromSlider();
        }

        private void SyncLimitLabelFromSlider()
        {
            _syncingLimit = true;
            int amount = Dailyspend_trackbar.Value * LimitStepDollars;
            DailySpendtxt.Text = $"${amount:N0}";
            _syncingLimit = false;
        }

        private void DailySpendtxt_Leave(object sender, EventArgs e)
        {
            string digits = new string(DailySpendtxt.Text.Where(char.IsDigit).ToArray());
            if (!int.TryParse(digits, out int amount))
            {
                SyncLimitLabelFromSlider();
                return;
            }

            int maxDollars = Dailyspend_trackbar.Maximum * LimitStepDollars;
            amount = Math.Clamp(amount, 0, maxDollars);
            int steps = (int)Math.Round(amount / (double)LimitStepDollars);

            _syncingLimit = true;
            Dailyspend_trackbar.Value = steps;
            DailySpendtxt.Text = $"${steps * LimitStepDollars:N0}";
            _syncingLimit = false;
        }



        public void SetCardData(string holder, string cardType, string wallet, string last4)
        {
            lblType.Text = $"{(cardType ?? "VIRTUAL").ToUpperInvariant()} CARD";
            lblNumber.Text = $"•••• •••• •••• {last4}";
            lblHolder.Text = string.IsNullOrWhiteSpace(holder) ? "Cardholder" : holder;
            lblWallet.Text = string.IsNullOrWhiteSpace(wallet) ? "Main Wallet" : wallet;
        }

        private void CardControl_Load(object sender, EventArgs e)
        {
        }

        private void roundedPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Dailyspend_trackbar_ValueChanged1()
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
            uiTextBox2.Text = _detailsVisible
                ? _cardNumberFull
                : $"•••• •••• •••• {_last4}";

            uiTextBox2.Text = _detailsVisible ? _cvv : "***";
            //txtExpiry.Text = _expiry;
        }

        private void FreezeCardBtn_Click(object sender, EventArgs e)
        {
            SetFrozen(!_isFrozen);

        }

        private void Dailyspend_trackbar_ValueChanged_1()
        {
        

        }
}
}
