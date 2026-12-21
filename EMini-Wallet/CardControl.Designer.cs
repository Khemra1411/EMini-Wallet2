namespace EMini_Wallet
{
    partial class CardControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            roundedPanel1 = new EMini_Wallet.Customcontrol.RoundedPanel();
            Showdetail_btn = new Sunny.UI.UIButton();
            FreezeCardBtn = new Sunny.UI.UIButton();
            DailySpendtxt = new Sunny.UI.UITextBox();
            Dailyspend_trackbar = new ReaLTaiizor.Controls.DungeonTrackBar();
            International_PaymentToggle = new ReaLTaiizor.Controls.DungeonToggleButton();
            OnlinePayment_ToggleBtn = new ReaLTaiizor.Controls.DungeonToggleButton();
            label3 = new Label();
            label8 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            CardPanel = new EMini_Wallet.Customcontrol.RoundedPanel();
            uiTextBox2 = new Sunny.UI.UITextBox();
            uiTextBox1 = new Sunny.UI.UITextBox();
            lblWallet = new ReaLTaiizor.Controls.LinkLabelEdit();
            lblNumber = new Label();
            lblHolder = new Label();
            label5 = new Label();
            label4 = new Label();
            lblType = new Label();
            lblcvv = new Label();
            labelexpire = new Label();
            roundedPanel1.SuspendLayout();
            CardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.White;
            roundedPanel1.Controls.Add(uiTextBox2);
            roundedPanel1.Controls.Add(Showdetail_btn);
            roundedPanel1.Controls.Add(uiTextBox1);
            roundedPanel1.Controls.Add(FreezeCardBtn);
            roundedPanel1.Controls.Add(DailySpendtxt);
            roundedPanel1.Controls.Add(Dailyspend_trackbar);
            roundedPanel1.Controls.Add(International_PaymentToggle);
            roundedPanel1.Controls.Add(OnlinePayment_ToggleBtn);
            roundedPanel1.Controls.Add(label3);
            roundedPanel1.Controls.Add(label8);
            roundedPanel1.Controls.Add(label13);
            roundedPanel1.Controls.Add(label14);
            roundedPanel1.Controls.Add(label15);
            roundedPanel1.Controls.Add(CardPanel);
            roundedPanel1.Location = new Point(2, -1);
            roundedPanel1.Margin = new Padding(2);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(516, 453);
            roundedPanel1.TabIndex = 12;
            roundedPanel1.Paint += roundedPanel1_Paint;
            // 
            // Showdetail_btn
            // 
            Showdetail_btn.FillColor = Color.FromArgb(247, 249, 252);
            Showdetail_btn.FillHoverColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.FillPressColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.Font = new Font("Microsoft Sans Serif", 12F);
            Showdetail_btn.ForeColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.Location = new Point(256, 226);
            Showdetail_btn.Margin = new Padding(2);
            Showdetail_btn.MinimumSize = new Size(1, 1);
            Showdetail_btn.Name = "Showdetail_btn";
            Showdetail_btn.Radius = 15;
            Showdetail_btn.RectColor = Color.Silver;
            Showdetail_btn.RectHoverColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.RectPressColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.Size = new Size(195, 38);
            Showdetail_btn.TabIndex = 22;
            Showdetail_btn.Text = "Show details";
            Showdetail_btn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // FreezeCardBtn
            // 
            FreezeCardBtn.FillColor = Color.FromArgb(247, 249, 252);
            FreezeCardBtn.FillHoverColor = Color.FromArgb(28, 53, 94);
            FreezeCardBtn.FillPressColor = Color.FromArgb(28, 53, 94);
            FreezeCardBtn.Font = new Font("Microsoft Sans Serif", 12F);
            FreezeCardBtn.ForeColor = Color.FromArgb(28, 53, 94);
            FreezeCardBtn.Location = new Point(27, 226);
            FreezeCardBtn.Margin = new Padding(2);
            FreezeCardBtn.MinimumSize = new Size(1, 1);
            FreezeCardBtn.Name = "FreezeCardBtn";
            FreezeCardBtn.Radius = 15;
            FreezeCardBtn.RectColor = Color.Silver;
            FreezeCardBtn.RectHoverColor = Color.FromArgb(28, 53, 94);
            FreezeCardBtn.RectPressColor = Color.FromArgb(28, 53, 94);
            FreezeCardBtn.Size = new Size(195, 38);
            FreezeCardBtn.TabIndex = 22;
            FreezeCardBtn.Text = "Freeze card";
            FreezeCardBtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            FreezeCardBtn.Click += FreezeCardBtn_Click;
            // 
            // DailySpendtxt
            // 
            DailySpendtxt.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            DailySpendtxt.ForeColor = Color.FromArgb(28, 53, 94);
            DailySpendtxt.Location = new Point(391, 370);
            DailySpendtxt.Margin = new Padding(4, 5, 4, 5);
            DailySpendtxt.MinimumSize = new Size(1, 10);
            DailySpendtxt.Name = "DailySpendtxt";
            DailySpendtxt.Padding = new Padding(4, 3, 4, 3);
            DailySpendtxt.RectColor = Color.White;
            DailySpendtxt.ShowText = false;
            DailySpendtxt.Size = new Size(75, 26);
            DailySpendtxt.TabIndex = 24;
            DailySpendtxt.Text = "$100";
            DailySpendtxt.TextAlignment = ContentAlignment.MiddleLeft;
            DailySpendtxt.Watermark = "";
            // 
            // Dailyspend_trackbar
            // 
            Dailyspend_trackbar.BorderColor = Color.FromArgb(200, 200, 200);
            Dailyspend_trackbar.DrawValueString = false;
            Dailyspend_trackbar.EmptyBackColor = Color.FromArgb(221, 221, 221);
            Dailyspend_trackbar.FillBackColor = Color.FromArgb(28, 53, 94);
            Dailyspend_trackbar.JumpToMouse = false;
            Dailyspend_trackbar.Location = new Point(32, 415);
            Dailyspend_trackbar.Margin = new Padding(2);
            Dailyspend_trackbar.Maximum = 10;
            Dailyspend_trackbar.Minimum = 0;
            Dailyspend_trackbar.MinimumSize = new Size(33, 13);
            Dailyspend_trackbar.Name = "Dailyspend_trackbar";
            Dailyspend_trackbar.Size = new Size(412, 22);
            Dailyspend_trackbar.TabIndex = 21;
            Dailyspend_trackbar.Text = "dungeonTrackBar1";
            Dailyspend_trackbar.ThumbBackColor = Color.FromArgb(244, 244, 244);
            Dailyspend_trackbar.ThumbBorderColor = Color.FromArgb(180, 180, 180);
            Dailyspend_trackbar.Value = 0;
            Dailyspend_trackbar.ValueDivison = ReaLTaiizor.Controls.DungeonTrackBar.ValueDivisor.By1;
            Dailyspend_trackbar.ValueToSet = 0F;
            Dailyspend_trackbar.ValueChanged += Dailyspend_trackbar_ValueChanged_1;
            // 
            // International_PaymentToggle
            // 
            International_PaymentToggle.Location = new Point(391, 334);
            International_PaymentToggle.Margin = new Padding(2);
            International_PaymentToggle.Name = "International_PaymentToggle";
            International_PaymentToggle.Size = new Size(79, 27);
            International_PaymentToggle.TabIndex = 19;
            International_PaymentToggle.Text = "dungeonToggleButton1";
            International_PaymentToggle.Toggled = false;
            International_PaymentToggle.ToggledBackColorA = Color.FromArgb(253, 253, 253);
            International_PaymentToggle.ToggledBackColorB = Color.FromArgb(240, 238, 237);
            International_PaymentToggle.ToggledBorderColorA = Color.FromArgb(28, 53, 94);
            International_PaymentToggle.ToggledBorderColorB = Color.FromArgb(28, 53, 94);
            International_PaymentToggle.ToggledBorderColorC = Color.FromArgb(181, 181, 181);
            International_PaymentToggle.ToggledBorderColorD = Color.FromArgb(181, 181, 181);
            International_PaymentToggle.ToggledColorA = Color.FromArgb(28, 53, 94);
            International_PaymentToggle.ToggledColorB = Color.FromArgb(28, 53, 94);
            International_PaymentToggle.ToggledColorC = Color.FromArgb(208, 208, 208);
            International_PaymentToggle.ToggledColorD = Color.FromArgb(226, 226, 226);
            International_PaymentToggle.ToggledIOColorA = Color.WhiteSmoke;
            International_PaymentToggle.ToggledIOColorB = Color.DimGray;
            International_PaymentToggle.ToggledOnOffColorA = Color.WhiteSmoke;
            International_PaymentToggle.ToggledOnOffColorB = Color.DimGray;
            International_PaymentToggle.ToggledYesNoColorA = Color.WhiteSmoke;
            International_PaymentToggle.ToggledYesNoColorB = Color.DimGray;
            International_PaymentToggle.Type = ReaLTaiizor.Controls.DungeonToggleButton._Type.IO;
            // 
            // OnlinePayment_ToggleBtn
            // 
            OnlinePayment_ToggleBtn.Location = new Point(389, 286);
            OnlinePayment_ToggleBtn.Margin = new Padding(2);
            OnlinePayment_ToggleBtn.Name = "OnlinePayment_ToggleBtn";
            OnlinePayment_ToggleBtn.Size = new Size(79, 27);
            OnlinePayment_ToggleBtn.TabIndex = 20;
            OnlinePayment_ToggleBtn.Text = "dungeonToggleButton1";
            OnlinePayment_ToggleBtn.Toggled = false;
            OnlinePayment_ToggleBtn.ToggledBackColorA = Color.FromArgb(253, 253, 253);
            OnlinePayment_ToggleBtn.ToggledBackColorB = Color.FromArgb(240, 238, 237);
            OnlinePayment_ToggleBtn.ToggledBorderColorA = Color.FromArgb(28, 53, 94);
            OnlinePayment_ToggleBtn.ToggledBorderColorB = Color.FromArgb(28, 53, 94);
            OnlinePayment_ToggleBtn.ToggledBorderColorC = Color.FromArgb(181, 181, 181);
            OnlinePayment_ToggleBtn.ToggledBorderColorD = Color.FromArgb(181, 181, 181);
            OnlinePayment_ToggleBtn.ToggledColorA = Color.FromArgb(28, 53, 94);
            OnlinePayment_ToggleBtn.ToggledColorB = Color.FromArgb(28, 53, 94);
            OnlinePayment_ToggleBtn.ToggledColorC = Color.FromArgb(208, 208, 208);
            OnlinePayment_ToggleBtn.ToggledColorD = Color.FromArgb(226, 226, 226);
            OnlinePayment_ToggleBtn.ToggledIOColorA = Color.WhiteSmoke;
            OnlinePayment_ToggleBtn.ToggledIOColorB = Color.DimGray;
            OnlinePayment_ToggleBtn.ToggledOnOffColorA = Color.WhiteSmoke;
            OnlinePayment_ToggleBtn.ToggledOnOffColorB = Color.DimGray;
            OnlinePayment_ToggleBtn.ToggledYesNoColorA = Color.WhiteSmoke;
            OnlinePayment_ToggleBtn.ToggledYesNoColorB = Color.DimGray;
            OnlinePayment_ToggleBtn.Type = ReaLTaiizor.Controls.DungeonToggleButton._Type.IO;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(34, 352);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(174, 19);
            label3.TabIndex = 17;
            label3.Text = "Spend in foreign currencies";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(32, 303);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.RightToLeft = RightToLeft.No;
            label8.Size = new Size(233, 19);
            label8.TabIndex = 18;
            label8.Text = "Allow e-commerce and subscriptions";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F);
            label13.ForeColor = Color.FromArgb(28, 53, 94);
            label13.Location = new Point(32, 377);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(148, 21);
            label13.TabIndex = 14;
            label13.Text = "Daily spending limit";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F);
            label14.ForeColor = Color.FromArgb(28, 53, 94);
            label14.Location = new Point(32, 331);
            label14.Margin = new Padding(2, 0, 2, 0);
            label14.Name = "label14";
            label14.Size = new Size(163, 21);
            label14.TabIndex = 15;
            label14.Text = "International payment";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F);
            label15.ForeColor = Color.FromArgb(28, 53, 94);
            label15.Location = new Point(30, 283);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Size = new Size(128, 21);
            label15.TabIndex = 16;
            label15.Text = "Online payments";
            // 
            // CardPanel
            // 
            CardPanel.BackColor = Color.FromArgb(24, 57, 86);
            CardPanel.Controls.Add(lblcvv);
            CardPanel.Controls.Add(lblWallet);
            CardPanel.Controls.Add(labelexpire);
            CardPanel.Controls.Add(lblNumber);
            CardPanel.Controls.Add(lblHolder);
            CardPanel.Controls.Add(label5);
            CardPanel.Controls.Add(label4);
            CardPanel.Controls.Add(lblType);
            CardPanel.Location = new Point(36, 20);
            CardPanel.Margin = new Padding(2);
            CardPanel.Name = "CardPanel";
            CardPanel.Size = new Size(424, 191);
            CardPanel.TabIndex = 13;
            // 
            // uiTextBox2
            // 
            uiTextBox2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiTextBox2.ForeColor = Color.White;
            uiTextBox2.Location = new Point(457, 236);
            uiTextBox2.Margin = new Padding(4, 5, 4, 5);
            uiTextBox2.MinimumSize = new Size(1, 10);
            uiTextBox2.Name = "uiTextBox2";
            uiTextBox2.Padding = new Padding(4, 3, 4, 3);
            uiTextBox2.RectColor = Color.White;
            uiTextBox2.ShowText = false;
            uiTextBox2.Size = new Size(36, 18);
            uiTextBox2.TabIndex = 26;
            uiTextBox2.Text = "***";
            uiTextBox2.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox2.Watermark = "";
            // 
            // uiTextBox1
            // 
            uiTextBox1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiTextBox1.ForeColor = Color.White;
            uiTextBox1.Location = new Point(454, 208);
            uiTextBox1.Margin = new Padding(4, 5, 4, 5);
            uiTextBox1.MinimumSize = new Size(1, 10);
            uiTextBox1.Name = "uiTextBox1";
            uiTextBox1.Padding = new Padding(4, 3, 4, 3);
            uiTextBox1.RectColor = Color.White;
            uiTextBox1.ShowText = false;
            uiTextBox1.Size = new Size(58, 18);
            uiTextBox1.TabIndex = 25;
            uiTextBox1.Text = "08 / 29";
            uiTextBox1.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox1.Watermark = "";
            // 
            // lblWallet
            // 
            lblWallet.ActiveLinkColor = Color.FromArgb(153, 34, 34);
            lblWallet.AutoSize = true;
            lblWallet.BackColor = Color.Transparent;
            lblWallet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblWallet.ForeColor = Color.White;
            lblWallet.LinkBehavior = LinkBehavior.NeverUnderline;
            lblWallet.LinkColor = Color.White;
            lblWallet.Location = new Point(21, 154);
            lblWallet.Margin = new Padding(2, 0, 2, 0);
            lblWallet.Name = "lblWallet";
            lblWallet.Size = new Size(151, 21);
            lblWallet.TabIndex = 6;
            lblWallet.TabStop = true;
            lblWallet.Text = "Main Wallet (USD)";
            lblWallet.VisitedLinkColor = Color.FromArgb(32, 34, 37);
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblNumber.ForeColor = SystemColors.ButtonHighlight;
            lblNumber.Location = new Point(21, 79);
            lblNumber.Margin = new Padding(2, 0, 2, 0);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(191, 30);
            lblNumber.TabIndex = 3;
            lblNumber.Text = "•••• •••• •••• 1234";
            // 
            // lblHolder
            // 
            lblHolder.AutoSize = true;
            lblHolder.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHolder.ForeColor = SystemColors.ButtonHighlight;
            lblHolder.Location = new Point(21, 29);
            lblHolder.Margin = new Padding(2, 0, 2, 0);
            lblHolder.Name = "lblHolder";
            lblHolder.Size = new Size(159, 25);
            lblHolder.TabIndex = 3;
            lblHolder.Text = "Everyday Virtual";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.LightGray;
            label5.Location = new Point(362, 143);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(30, 15);
            label5.TabIndex = 3;
            label5.Text = "CVV";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.LightGray;
            label4.Location = new Point(293, 143);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 3;
            label4.Text = "EXPIRES";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblType.ForeColor = Color.LightGray;
            lblType.Location = new Point(21, 14);
            lblType.Margin = new Padding(2, 0, 2, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(92, 15);
            lblType.TabIndex = 3;
            lblType.Text = "VIRTUAL CARD";
            // 
            // lblcvv
            // 
            lblcvv.AutoSize = true;
            lblcvv.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblcvv.ForeColor = Color.White;
            lblcvv.Location = new Point(365, 160);
            lblcvv.Name = "lblcvv";
            lblcvv.Size = new Size(22, 15);
            lblcvv.TabIndex = 28;
            lblcvv.Text = "***";
            // 
            // labelexpire
            // 
            labelexpire.AutoSize = true;
            labelexpire.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            labelexpire.ForeColor = Color.White;
            labelexpire.Location = new Point(296, 158);
            labelexpire.Name = "labelexpire";
            labelexpire.Size = new Size(46, 15);
            labelexpire.TabIndex = 29;
            labelexpire.Text = "25 / 30";
            // 
            // CardControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(roundedPanel1);
            Name = "CardControl";
            Size = new Size(516, 453);
            Load += CardControl_Load;
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            CardPanel.ResumeLayout(false);
            CardPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Customcontrol.RoundedPanel roundedPanel1;
        private Sunny.UI.UIButton Showdetail_btn;
        private Sunny.UI.UIButton FreezeCardBtn;
        private Sunny.UI.UITextBox DailySpendtxt;
        private ReaLTaiizor.Controls.DungeonTrackBar Dailyspend_trackbar;
        private ReaLTaiizor.Controls.DungeonToggleButton International_PaymentToggle;
        private ReaLTaiizor.Controls.DungeonToggleButton OnlinePayment_ToggleBtn;
        private Label label3;
        private Label label8;
        private Label label13;
        private Label label14;
        private Label label15;
        private Customcontrol.RoundedPanel CardPanel;
        private Sunny.UI.UITextBox uiTextBox2;
        private Sunny.UI.UITextBox uiTextBox1;
        private ReaLTaiizor.Controls.LinkLabelEdit lblWallet;
        private Label lblNumber;
        private Label lblHolder;
        private Label label5;
        private Label label4;
        private Label lblType;
        private Label lblcvv;
        private Label labelexpire;
    }
}