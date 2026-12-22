namespace EMini_Wallet
{
    partial class CardFrm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CardFrm));
            bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            label2 = new Label();
            pnlMain = new Panel();
            uiButton5 = new Sunny.UI.UIButton();
            flowCards = new FlowLayoutPanel();
            CreateCard_BTN = new Sunny.UI.UIButton();
            uiTextBox2 = new Sunny.UI.UITextBox();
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
            lblcvv = new Label();
            labelexpire = new Label();
            lblWallet = new ReaLTaiizor.Controls.LinkLabelEdit();
            lblnum = new Label();
            lblHolder = new Label();
            label5 = new Label();
            label4 = new Label();
            lblType = new Label();
            uiContextMenuStrip1 = new Sunny.UI.UIContextMenuStrip(components);
            uiPanel1 = new Sunny.UI.UIPanel();
            roundedPictureBox1 = new EMini_Wallet.Customcontrol.RoundedPictureBox();
            uiButton12 = new Sunny.UI.UIButton();
            uiButton4 = new Sunny.UI.UIButton();
            uiButton3 = new Sunny.UI.UIButton();
            uiButton2 = new Sunny.UI.UIButton();
            uiButton1 = new Sunny.UI.UIButton();
            uiLabel1 = new Sunny.UI.UILabel();
            pnlMain.SuspendLayout();
            roundedPanel1.SuspendLayout();
            CardPanel.SuspendLayout();
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).BeginInit();
            SuspendLayout();
            // 
            // bigLabel1
            // 
            bigLabel1.AutoSize = true;
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bigLabel1.ForeColor = Color.FromArgb(28, 53, 94);
            bigLabel1.Location = new Point(16, 59);
            bigLabel1.Margin = new Padding(2, 0, 2, 0);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(78, 32);
            bigLabel1.TabIndex = 0;
            bigLabel1.Text = "Cards";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(19, 95);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(351, 17);
            label2.TabIndex = 1;
            label2.Text = "Manage virtual and physical cards linked to your wallets.";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(247, 249, 252);
            pnlMain.Controls.Add(uiButton5);
            pnlMain.Controls.Add(flowCards);
            pnlMain.Controls.Add(CreateCard_BTN);
            pnlMain.Controls.Add(uiTextBox2);
            pnlMain.Controls.Add(roundedPanel1);
            pnlMain.Controls.Add(label2);
            pnlMain.Controls.Add(bigLabel1);
            pnlMain.ForeColor = Color.DimGray;
            pnlMain.Location = new Point(253, 0);
            pnlMain.Margin = new Padding(2);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1095, 637);
            pnlMain.TabIndex = 2;
            pnlMain.Paint += pnlMain_Paint;
            // 
            // uiButton5
            // 
            uiButton5.BackColor = Color.Transparent;
            uiButton5.BackgroundImage = (Image)resources.GetObject("uiButton5.BackgroundImage");
            uiButton5.BackgroundImageLayout = ImageLayout.Stretch;
            uiButton5.FillColor = Color.Transparent;
            uiButton5.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton5.Location = new Point(1042, 12);
            uiButton5.MinimumSize = new Size(1, 1);
            uiButton5.Name = "uiButton5";
            uiButton5.RectColor = Color.Transparent;
            uiButton5.RectHoverColor = Color.WhiteSmoke;
            uiButton5.RectPressColor = Color.WhiteSmoke;
            uiButton5.Size = new Size(25, 25);
            uiButton5.TabIndex = 49;
            uiButton5.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton5.Click += uiButton5_Click;
            // 
            // flowCards
            // 
            flowCards.Location = new Point(549, 124);
            flowCards.Name = "flowCards";
            flowCards.Size = new Size(516, 466);
            flowCards.TabIndex = 48;
            // 
            // CreateCard_BTN
            // 
            CreateCard_BTN.BackColor = Color.Transparent;
            CreateCard_BTN.FillColor = Color.FromArgb(28, 53, 94);
            CreateCard_BTN.FillHoverColor = Color.LightSlateGray;
            CreateCard_BTN.FillPressColor = Color.LightSlateGray;
            CreateCard_BTN.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CreateCard_BTN.Location = new Point(908, 59);
            CreateCard_BTN.MinimumSize = new Size(1, 1);
            CreateCard_BTN.Name = "CreateCard_BTN";
            CreateCard_BTN.Radius = 16;
            CreateCard_BTN.RectColor = Color.WhiteSmoke;
            CreateCard_BTN.RectHoverColor = Color.WhiteSmoke;
            CreateCard_BTN.RectPressColor = Color.WhiteSmoke;
            CreateCard_BTN.Size = new Size(144, 39);
            CreateCard_BTN.TabIndex = 47;
            CreateCard_BTN.Text = "Create Card";
            CreateCard_BTN.TipsFont = new Font("Microsoft Sans Serif", 9F);
            CreateCard_BTN.Click += CreateCard_BTN_Click;
            // 
            // uiTextBox2
            // 
            uiTextBox2.FillColor = Color.FromArgb(247, 249, 252);
            uiTextBox2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiTextBox2.ForeColor = Color.White;
            uiTextBox2.Location = new Point(465, 25);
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
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.White;
            roundedPanel1.Controls.Add(Showdetail_btn);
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
            roundedPanel1.Location = new Point(19, 137);
            roundedPanel1.Margin = new Padding(2);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(516, 453);
            roundedPanel1.TabIndex = 11;
            // 
            // Showdetail_btn
            // 
            Showdetail_btn.FillColor = Color.White;
            Showdetail_btn.FillHoverColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.FillPressColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            Showdetail_btn.ForeColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.Location = new Point(265, 230);
            Showdetail_btn.Margin = new Padding(2);
            Showdetail_btn.MinimumSize = new Size(1, 1);
            Showdetail_btn.Name = "Showdetail_btn";
            Showdetail_btn.Radius = 15;
            Showdetail_btn.RectColor = Color.Silver;
            Showdetail_btn.RectHoverColor = Color.Silver;
            Showdetail_btn.RectPressColor = Color.Silver;
            Showdetail_btn.Size = new Size(195, 38);
            Showdetail_btn.TabIndex = 22;
            Showdetail_btn.Text = "Show details";
            Showdetail_btn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            Showdetail_btn.Click += Showdetail_btn_Click;
            // 
            // FreezeCardBtn
            // 
            FreezeCardBtn.FillColor = Color.White;
            FreezeCardBtn.FillHoverColor = Color.FromArgb(28, 53, 94);
            FreezeCardBtn.FillPressColor = Color.FromArgb(28, 53, 94);
            FreezeCardBtn.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            FreezeCardBtn.ForeColor = Color.FromArgb(28, 53, 94);
            FreezeCardBtn.Location = new Point(36, 230);
            FreezeCardBtn.Margin = new Padding(2);
            FreezeCardBtn.MinimumSize = new Size(1, 1);
            FreezeCardBtn.Name = "FreezeCardBtn";
            FreezeCardBtn.Radius = 15;
            FreezeCardBtn.RectColor = Color.Silver;
            FreezeCardBtn.RectHoverColor = Color.Silver;
            FreezeCardBtn.RectPressColor = Color.Silver;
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
            DailySpendtxt.Location = new Point(400, 374);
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
            Dailyspend_trackbar.Location = new Point(41, 419);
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
            Dailyspend_trackbar.ValueChanged += Dailyspend_trackbar_ValueChanged;
            // 
            // International_PaymentToggle
            // 
            International_PaymentToggle.Location = new Point(400, 338);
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
            OnlinePayment_ToggleBtn.Location = new Point(398, 290);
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
            label3.Location = new Point(43, 356);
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
            label8.Location = new Point(41, 307);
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
            label13.Location = new Point(41, 381);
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
            label14.Location = new Point(41, 335);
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
            label15.Location = new Point(39, 287);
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
            CardPanel.Controls.Add(labelexpire);
            CardPanel.Controls.Add(lblWallet);
            CardPanel.Controls.Add(lblnum);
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
            // lblcvv
            // 
            lblcvv.AutoSize = true;
            lblcvv.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblcvv.ForeColor = Color.White;
            lblcvv.Location = new Point(365, 161);
            lblcvv.Name = "lblcvv";
            lblcvv.Size = new Size(22, 15);
            lblcvv.TabIndex = 27;
            lblcvv.Text = "***";
            // 
            // labelexpire
            // 
            labelexpire.AutoSize = true;
            labelexpire.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            labelexpire.ForeColor = Color.White;
            labelexpire.Location = new Point(296, 159);
            labelexpire.Name = "labelexpire";
            labelexpire.Size = new Size(46, 15);
            labelexpire.TabIndex = 27;
            labelexpire.Text = "08 / 29";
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
            // lblnum
            // 
            lblnum.AutoSize = true;
            lblnum.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblnum.ForeColor = SystemColors.ButtonHighlight;
            lblnum.Location = new Point(21, 79);
            lblnum.Margin = new Padding(2, 0, 2, 0);
            lblnum.Name = "lblnum";
            lblnum.Size = new Size(191, 30);
            lblnum.TabIndex = 3;
            lblnum.Text = "•••• •••• •••• 9042";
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
            // uiContextMenuStrip1
            // 
            uiContextMenuStrip1.BackColor = Color.FromArgb(243, 249, 255);
            uiContextMenuStrip1.Font = new Font("Microsoft Sans Serif", 12F);
            uiContextMenuStrip1.ImageScalingSize = new Size(24, 24);
            uiContextMenuStrip1.Name = "uiContextMenuStrip1";
            uiContextMenuStrip1.Size = new Size(61, 4);
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.FromArgb(28, 53, 94);
            uiPanel1.Controls.Add(roundedPictureBox1);
            uiPanel1.Controls.Add(uiButton12);
            uiPanel1.Controls.Add(uiButton4);
            uiPanel1.Controls.Add(uiButton3);
            uiPanel1.Controls.Add(uiButton2);
            uiPanel1.Controls.Add(uiButton1);
            uiPanel1.Controls.Add(uiLabel1);
            uiPanel1.Dock = DockStyle.Left;
            uiPanel1.FillColor = Color.FromArgb(28, 53, 94);
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(0, 0);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MaximumSize = new Size(300, 0);
            uiPanel1.MinimumSize = new Size(200, 0);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(252, 637);
            uiPanel1.TabIndex = 3;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            uiPanel1.Click += uiPanel1_Click;
            // 
            // roundedPictureBox1
            // 
            roundedPictureBox1.CornerRadius = 8;
            roundedPictureBox1.Image = (Image)resources.GetObject("roundedPictureBox1.Image");
            roundedPictureBox1.Location = new Point(25, 47);
            roundedPictureBox1.Name = "roundedPictureBox1";
            roundedPictureBox1.Size = new Size(46, 46);
            roundedPictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            roundedPictureBox1.TabIndex = 26;
            roundedPictureBox1.TabStop = false;
            // 
            // uiButton12
            // 
            uiButton12.FillColor = Color.FromArgb(28, 53, 94);
            uiButton12.FillHoverColor = Color.Gold;
            uiButton12.FillPressColor = Color.Gold;
            uiButton12.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton12.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton12.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton12.Location = new Point(0, 552);
            uiButton12.MinimumSize = new Size(1, 1);
            uiButton12.Name = "uiButton12";
            uiButton12.Radius = 15;
            uiButton12.RectColor = Color.Transparent;
            uiButton12.RectHoverColor = Color.Transparent;
            uiButton12.RectPressColor = Color.Transparent;
            uiButton12.Size = new Size(252, 40);
            uiButton12.TabIndex = 8;
            uiButton12.Text = "Log out";
            uiButton12.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton12.TipsForeColor = Color.Transparent;
            // 
            // uiButton4
            // 
            uiButton4.FillColor = Color.Gold;
            uiButton4.FillHoverColor = Color.Gold;
            uiButton4.FillPressColor = Color.Gold;
            uiButton4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton4.ForeColor = Color.FromArgb(28, 53, 94);
            uiButton4.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton4.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton4.Location = new Point(0, 314);
            uiButton4.MinimumSize = new Size(1, 1);
            uiButton4.Name = "uiButton4";
            uiButton4.Radius = 15;
            uiButton4.RectColor = Color.Transparent;
            uiButton4.RectHoverColor = Color.Transparent;
            uiButton4.RectPressColor = Color.Transparent;
            uiButton4.Size = new Size(252, 40);
            uiButton4.TabIndex = 8;
            uiButton4.Text = "Card";
            uiButton4.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton4.TipsForeColor = Color.Transparent;
            // 
            // uiButton3
            // 
            uiButton3.FillColor = Color.FromArgb(28, 53, 94);
            uiButton3.FillHoverColor = Color.Gold;
            uiButton3.FillPressColor = Color.Gold;
            uiButton3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton3.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton3.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton3.Location = new Point(0, 254);
            uiButton3.MinimumSize = new Size(1, 1);
            uiButton3.Name = "uiButton3";
            uiButton3.Radius = 15;
            uiButton3.RectColor = Color.Transparent;
            uiButton3.RectHoverColor = Color.Transparent;
            uiButton3.RectPressColor = Color.Transparent;
            uiButton3.Size = new Size(252, 40);
            uiButton3.TabIndex = 8;
            uiButton3.Text = "History";
            uiButton3.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton3.TipsForeColor = Color.Transparent;
            uiButton3.Click += uiButton3_Click;
            // 
            // uiButton2
            // 
            uiButton2.FillColor = Color.FromArgb(28, 53, 94);
            uiButton2.FillHoverColor = Color.Gold;
            uiButton2.FillPressColor = Color.Gold;
            uiButton2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton2.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton2.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton2.Location = new Point(0, 194);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Radius = 15;
            uiButton2.RectColor = Color.Transparent;
            uiButton2.RectHoverColor = Color.Transparent;
            uiButton2.RectPressColor = Color.Transparent;
            uiButton2.Size = new Size(252, 40);
            uiButton2.TabIndex = 8;
            uiButton2.Text = "My Wallet";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton2.TipsForeColor = Color.Transparent;
            uiButton2.Click += uiButton2_Click;
            // 
            // uiButton1
            // 
            uiButton1.FillColor = Color.FromArgb(28, 53, 94);
            uiButton1.FillHoverColor = Color.Gold;
            uiButton1.FillPressColor = Color.Gold;
            uiButton1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton1.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton1.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton1.Location = new Point(0, 134);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 15;
            uiButton1.RectColor = Color.Transparent;
            uiButton1.RectHoverColor = Color.Transparent;
            uiButton1.RectPressColor = Color.Transparent;
            uiButton1.Size = new Size(252, 40);
            uiButton1.TabIndex = 8;
            uiButton1.Text = "Dashboard";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.TipsForeColor = Color.Transparent;
            uiButton1.Click += uiButton1_Click;
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.Gold;
            uiLabel1.Location = new Point(72, 53);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(127, 35);
            uiLabel1.TabIndex = 7;
            uiLabel1.Text = "PayPocket";
            // 
            // CardFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1347, 637);
            Controls.Add(uiPanel1);
            Controls.Add(pnlMain);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            Name = "CardFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CardFrm";
            Load += NewCardFrm_Load;
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            CardPanel.ResumeLayout(false);
            CardPanel.PerformLayout();
            uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private Label label2;
        private Panel pnlMain;
        private Customcontrol.RoundedPanel roundedPanel1;
        private ReaLTaiizor.Controls.DungeonTrackBar Dailyspend_trackbar;
        private ReaLTaiizor.Controls.DungeonToggleButton International_PaymentToggle;
        private ReaLTaiizor.Controls.DungeonToggleButton OnlinePayment_ToggleBtn;
        private Label label3;
        private Label label8;
        private Label label13;
        private Label label14;
        private Label label15;
        private Customcontrol.RoundedPanel CardPanel;
        private ReaLTaiizor.Controls.LinkLabelEdit lblWallet;
        private Label lblnum;
        private Label lblHolder;
        private Label lblType;
        private Sunny.UI.UIButton FreezeCardBtn;
        private Sunny.UI.UITextBox DailySpendtxt;
        private Sunny.UI.UIButton Showdetail_btn;
        private Label label5;
        private Label label4;
        private Sunny.UI.UIContextMenuStrip uiContextMenuStrip1;
        private Sunny.UI.UIButton CreateCard_BTN;
        private FlowLayoutPanel flowCards;
        private Label labelexpire;
        private Label lblcvv;
        private Sunny.UI.UITextBox uiTextBox2;
        private Sunny.UI.UIPanel uiPanel1;
        private Customcontrol.RoundedPictureBox roundedPictureBox1;
        private Sunny.UI.UIButton uiButton12;
        private Sunny.UI.UIButton uiButton4;
        private Sunny.UI.UIButton uiButton3;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton uiButton5;
    }
}
