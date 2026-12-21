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
            linkLabelEdit2 = new ReaLTaiizor.Controls.LinkLabelEdit();
            uiLabel1 = new Sunny.UI.UILabel();
            label16 = new Label();
            label17 = new Label();
            label5 = new Label();
            label4 = new Label();
            label18 = new Label();
            CreateCardBtn = new Sunny.UI.UIButton();
            uiContextMenuStrip1 = new Sunny.UI.UIContextMenuStrip(components);
            uiAvatar1 = new Sunny.UI.UIAvatar();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiButton12 = new Sunny.UI.UIButton();
            uiButton4 = new Sunny.UI.UIButton();
            uiButton3 = new Sunny.UI.UIButton();
            uiButton2 = new Sunny.UI.UIButton();
            uiButton1 = new Sunny.UI.UIButton();
            uiLabel2 = new Sunny.UI.UILabel();
            pictureBox2 = new PictureBox();
            pnlMain.SuspendLayout();
            roundedPanel1.SuspendLayout();
            CardPanel.SuspendLayout();
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // bigLabel1
            // 
            bigLabel1.AutoSize = true;
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            bigLabel1.ForeColor = Color.FromArgb(28, 53, 94);
            bigLabel1.Location = new Point(94, 51);
            bigLabel1.Margin = new Padding(2, 0, 2, 0);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(95, 41);
            bigLabel1.TabIndex = 0;
            bigLabel1.Text = "Cards";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(124, 135, 150);
            label2.Location = new Point(99, 87);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(381, 20);
            label2.TabIndex = 1;
            label2.Text = "Manage virtual and physical cards linked to your wallets.";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(247, 249, 252);
            pnlMain.BorderStyle = BorderStyle.Fixed3D;
            pnlMain.Controls.Add(uiAvatar1);
            pnlMain.Controls.Add(roundedPanel1);
            pnlMain.Controls.Add(CreateCardBtn);
            pnlMain.Controls.Add(label2);
            pnlMain.Controls.Add(bigLabel1);
            pnlMain.ForeColor = Color.DimGray;
            pnlMain.Location = new Point(253, 0);
            pnlMain.Margin = new Padding(2);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1242, 1060);
            pnlMain.TabIndex = 2;
            pnlMain.Paint += pnlMain_Paint;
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
            roundedPanel1.Location = new Point(99, 116);
            roundedPanel1.Margin = new Padding(2);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(500, 469);
            roundedPanel1.TabIndex = 11;
            // 
            // Showdetail_btn
            // 
            Showdetail_btn.FillColor = Color.FromArgb(247, 249, 252);
            Showdetail_btn.FillHoverColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.FillPressColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.Font = new Font("Microsoft Sans Serif", 12F);
            Showdetail_btn.ForeColor = Color.FromArgb(28, 53, 94);
            Showdetail_btn.Location = new Point(265, 230);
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
            FreezeCardBtn.Location = new Point(36, 230);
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
            CardPanel.Controls.Add(uiTextBox2);
            CardPanel.Controls.Add(uiTextBox1);
            CardPanel.Controls.Add(linkLabelEdit2);
            CardPanel.Controls.Add(uiLabel1);
            CardPanel.Controls.Add(label16);
            CardPanel.Controls.Add(label17);
            CardPanel.Controls.Add(label5);
            CardPanel.Controls.Add(label4);
            CardPanel.Controls.Add(label18);
            CardPanel.Location = new Point(36, 20);
            CardPanel.Margin = new Padding(2);
            CardPanel.Name = "CardPanel";
            CardPanel.Size = new Size(424, 191);
            CardPanel.TabIndex = 13;
            // 
            // uiTextBox2
            // 
            uiTextBox2.FillColor = Color.FromArgb(24, 57, 86);
            uiTextBox2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiTextBox2.ForeColor = Color.White;
            uiTextBox2.Location = new Point(362, 158);
            uiTextBox2.Margin = new Padding(4, 5, 4, 5);
            uiTextBox2.MinimumSize = new Size(1, 10);
            uiTextBox2.Name = "uiTextBox2";
            uiTextBox2.Padding = new Padding(4, 3, 4, 3);
            uiTextBox2.RectColor = Color.FromArgb(28, 53, 94);
            uiTextBox2.ShowText = false;
            uiTextBox2.Size = new Size(36, 18);
            uiTextBox2.TabIndex = 26;
            uiTextBox2.Text = "***";
            uiTextBox2.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox2.Watermark = "";
            // 
            // uiTextBox1
            // 
            uiTextBox1.FillColor = Color.FromArgb(24, 57, 86);
            uiTextBox1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiTextBox1.ForeColor = Color.White;
            uiTextBox1.Location = new Point(293, 158);
            uiTextBox1.Margin = new Padding(4, 5, 4, 5);
            uiTextBox1.MinimumSize = new Size(1, 10);
            uiTextBox1.Name = "uiTextBox1";
            uiTextBox1.Padding = new Padding(4, 3, 4, 3);
            uiTextBox1.RectColor = Color.FromArgb(28, 53, 94);
            uiTextBox1.ShowText = false;
            uiTextBox1.Size = new Size(58, 18);
            uiTextBox1.TabIndex = 25;
            uiTextBox1.Text = "08 / 29";
            uiTextBox1.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox1.Watermark = "";
            // 
            // linkLabelEdit2
            // 
            linkLabelEdit2.ActiveLinkColor = Color.FromArgb(153, 34, 34);
            linkLabelEdit2.AutoSize = true;
            linkLabelEdit2.BackColor = Color.Transparent;
            linkLabelEdit2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            linkLabelEdit2.ForeColor = Color.White;
            linkLabelEdit2.LinkBehavior = LinkBehavior.NeverUnderline;
            linkLabelEdit2.LinkColor = Color.White;
            linkLabelEdit2.Location = new Point(21, 154);
            linkLabelEdit2.Margin = new Padding(2, 0, 2, 0);
            linkLabelEdit2.Name = "linkLabelEdit2";
            linkLabelEdit2.Size = new Size(151, 21);
            linkLabelEdit2.TabIndex = 6;
            linkLabelEdit2.TabStop = true;
            linkLabelEdit2.Text = "Main Wallet (USD)";
            linkLabelEdit2.VisitedLinkColor = Color.FromArgb(32, 34, 37);
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.FromArgb(236, 253, 245);
            uiLabel1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(16, 185, 129);
            uiLabel1.Location = new Point(345, 19);
            uiLabel1.Margin = new Padding(2, 0, 2, 0);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(54, 18);
            uiLabel1.TabIndex = 5;
            uiLabel1.Text = "Active";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label16.ForeColor = SystemColors.ButtonHighlight;
            label16.Location = new Point(21, 79);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(191, 30);
            label16.TabIndex = 3;
            label16.Text = "•••• •••• •••• 9042";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label17.ForeColor = SystemColors.ButtonHighlight;
            label17.Location = new Point(21, 29);
            label17.Margin = new Padding(2, 0, 2, 0);
            label17.Name = "label17";
            label17.Size = new Size(159, 25);
            label17.TabIndex = 3;
            label17.Text = "Everyday Virtual";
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
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.LightGray;
            label18.Location = new Point(21, 14);
            label18.Margin = new Padding(2, 0, 2, 0);
            label18.Name = "label18";
            label18.Size = new Size(92, 15);
            label18.TabIndex = 3;
            label18.Text = "VIRTUAL CARD";
            // 
            // CreateCardBtn
            // 
            CreateCardBtn.BackColor = Color.White;
            CreateCardBtn.FillColor = Color.FromArgb(28, 53, 94);
            CreateCardBtn.FillHoverColor = SystemColors.HotTrack;
            CreateCardBtn.FillPressColor = SystemColors.HotTrack;
            CreateCardBtn.FillSelectedColor = Color.RoyalBlue;
            CreateCardBtn.Font = new Font("Microsoft Sans Serif", 12F);
            CreateCardBtn.ForePressColor = Color.WhiteSmoke;
            CreateCardBtn.Location = new Point(996, 51);
            CreateCardBtn.Margin = new Padding(2);
            CreateCardBtn.MinimumSize = new Size(1, 1);
            CreateCardBtn.Name = "CreateCardBtn";
            CreateCardBtn.Radius = 20;
            CreateCardBtn.RectColor = Color.FromArgb(28, 53, 94);
            CreateCardBtn.RectHoverColor = Color.FromArgb(28, 53, 94);
            CreateCardBtn.RectPressColor = SystemColors.HotTrack;
            CreateCardBtn.RectSelectedColor = Color.RoyalBlue;
            CreateCardBtn.Size = new Size(134, 36);
            CreateCardBtn.TabIndex = 23;
            CreateCardBtn.Text = "Create Card";
            CreateCardBtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            CreateCardBtn.Click += btnCreateCard_Click;
            // 
            // uiContextMenuStrip1
            // 
            uiContextMenuStrip1.BackColor = Color.FromArgb(243, 249, 255);
            uiContextMenuStrip1.Font = new Font("Microsoft Sans Serif", 12F);
            uiContextMenuStrip1.ImageScalingSize = new Size(24, 24);
            uiContextMenuStrip1.Name = "uiContextMenuStrip1";
            uiContextMenuStrip1.Size = new Size(61, 4);
            // 
            // uiAvatar1
            // 
            uiAvatar1.Font = new Font("Microsoft Sans Serif", 12F);
            uiAvatar1.Location = new Point(703, 122);
            uiAvatar1.MinimumSize = new Size(1, 1);
            uiAvatar1.Name = "uiAvatar1";
            uiAvatar1.Size = new Size(60, 60);
            uiAvatar1.TabIndex = 24;
            uiAvatar1.Text = "uiAvatar1";
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.FromArgb(28, 53, 94);
            uiPanel1.Controls.Add(uiButton12);
            uiPanel1.Controls.Add(uiButton4);
            uiPanel1.Controls.Add(uiButton3);
            uiPanel1.Controls.Add(uiButton2);
            uiPanel1.Controls.Add(uiButton1);
            uiPanel1.Controls.Add(uiLabel2);
            uiPanel1.Controls.Add(pictureBox2);
            uiPanel1.Dock = DockStyle.Left;
            uiPanel1.FillColor = Color.FromArgb(28, 53, 94);
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(0, 0);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MaximumSize = new Size(300, 0);
            uiPanel1.MinimumSize = new Size(200, 0);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(252, 641);
            uiPanel1.TabIndex = 3;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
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
            uiButton12.Size = new Size(252, 40);
            uiButton12.TabIndex = 8;
            uiButton12.Text = "Log out";
            uiButton12.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton12.TipsForeColor = Color.Transparent;
            // 
            // uiButton4
            // 
            uiButton4.FillColor = Color.FromArgb(28, 53, 94);
            uiButton4.FillHoverColor = Color.Gold;
            uiButton4.FillPressColor = Color.Gold;
            uiButton4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton4.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton4.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton4.Location = new Point(0, 314);
            uiButton4.MinimumSize = new Size(1, 1);
            uiButton4.Name = "uiButton4";
            uiButton4.Radius = 15;
            uiButton4.RectColor = Color.Transparent;
            uiButton4.RectHoverColor = Color.Transparent;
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
            uiButton3.Size = new Size(252, 40);
            uiButton3.TabIndex = 8;
            uiButton3.Text = "History";
            uiButton3.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton3.TipsForeColor = Color.Transparent;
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
            uiButton2.Size = new Size(252, 40);
            uiButton2.TabIndex = 8;
            uiButton2.Text = "My Wallet";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton2.TipsForeColor = Color.Transparent;
            // 
            // uiButton1
            // 
            uiButton1.FillColor = Color.Gold;
            uiButton1.FillHoverColor = Color.Gold;
            uiButton1.FillPressColor = Color.Gold;
            uiButton1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton1.ForeColor = Color.FromArgb(28, 53, 94);
            uiButton1.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton1.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton1.Location = new Point(0, 134);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 15;
            uiButton1.RectColor = Color.Transparent;
            uiButton1.RectHoverColor = Color.Transparent;
            uiButton1.Size = new Size(252, 40);
            uiButton1.TabIndex = 8;
            uiButton1.Text = "Dashboard";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.TipsForeColor = Color.Transparent;
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.Gold;
            uiLabel2.Location = new Point(72, 53);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(127, 35);
            uiLabel2.TabIndex = 7;
            uiLabel2.Text = "PayPocket";
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(25, 47);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(41, 41);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // CardFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1351, 641);
            Controls.Add(uiPanel1);
            Controls.Add(pnlMain);
            Margin = new Padding(2);
            Name = "CardFrm";
            Text = "CardFrm";
            Load += NewCardFrm_Load;
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            CardPanel.ResumeLayout(false);
            CardPanel.PerformLayout();
            uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private Label label2;
        private Panel pnlMain;
        private Customcontrol.RoundedPanel roundedPanel1;
        private Sunny.UI.UIButton CreateCardBtn;
        private ReaLTaiizor.Controls.DungeonTrackBar Dailyspend_trackbar;
        private ReaLTaiizor.Controls.DungeonToggleButton International_PaymentToggle;
        private ReaLTaiizor.Controls.DungeonToggleButton OnlinePayment_ToggleBtn;
        private Label label3;
        private Label label8;
        private Label label13;
        private Label label14;
        private Label label15;
        private Customcontrol.RoundedPanel CardPanel;
        private ReaLTaiizor.Controls.LinkLabelEdit linkLabelEdit2;
        private Sunny.UI.UILabel uiLabel1;
        private Label label16;
        private Label label17;
        private Label label18;
        private Sunny.UI.UIButton FreezeCardBtn;
        private Sunny.UI.UITextBox DailySpendtxt;
        private Sunny.UI.UIButton Showdetail_btn;
        private Sunny.UI.UITextBox uiTextBox1;
        private Label label5;
        private Label label4;
        private Sunny.UI.UITextBox uiTextBox2;
        private Sunny.UI.UIContextMenuStrip uiContextMenuStrip1;
        private Sunny.UI.UIAvatar uiAvatar1;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIButton uiButton12;
        private Sunny.UI.UIButton uiButton4;
        private Sunny.UI.UIButton uiButton3;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UILabel uiLabel2;
        private PictureBox pictureBox2;
    }
}