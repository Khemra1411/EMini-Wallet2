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
            SidePanel = new Sunny.UI.UIPanel();
            pictureBox2 = new PictureBox();
            logoutbtn = new Sunny.UI.UIButton();
            Cardbtn = new Sunny.UI.UIButton();
            Historybtn = new Sunny.UI.UIButton();
            Mywalletbtn = new Sunny.UI.UIButton();
            dashboardbtn = new Sunny.UI.UIButton();
            label1 = new Label();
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
            uiPanel1 = new Sunny.UI.UIPanel();
            SidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlMain.SuspendLayout();
            roundedPanel1.SuspendLayout();
            CardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // SidePanel
            // 
            SidePanel.BackColor = SystemColors.ActiveCaption;
            SidePanel.Controls.Add(pictureBox2);
            SidePanel.Controls.Add(logoutbtn);
            SidePanel.Controls.Add(Cardbtn);
            SidePanel.Controls.Add(Historybtn);
            SidePanel.Controls.Add(Mywalletbtn);
            SidePanel.Controls.Add(dashboardbtn);
            SidePanel.Controls.Add(label1);
            SidePanel.FillColor = Color.FromArgb(28, 53, 94);
            SidePanel.Font = new Font("Microsoft Sans Serif", 12F);
            SidePanel.Location = new Point(0, -1);
            SidePanel.Margin = new Padding(4, 5, 4, 5);
            SidePanel.MinimumSize = new Size(1, 1);
            SidePanel.Name = "SidePanel";
            SidePanel.RectColor = Color.Transparent;
            SidePanel.Size = new Size(284, 974);
            SidePanel.TabIndex = 1;
            SidePanel.Text = null;
            SidePanel.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(38, 62);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(62, 67);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // logoutbtn
            // 
            logoutbtn.AllowDrop = true;
            logoutbtn.BackColor = Color.Transparent;
            logoutbtn.BackgroundImage = (Image)resources.GetObject("logoutbtn.BackgroundImage");
            logoutbtn.BackgroundImageLayout = ImageLayout.Zoom;
            logoutbtn.DialogResult = DialogResult.Yes;
            logoutbtn.FillColor = Color.FromArgb(202, 161, 45);
            logoutbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            logoutbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            logoutbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            logoutbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            logoutbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logoutbtn.ForeColor = Color.FromArgb(28, 53, 94);
            logoutbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            logoutbtn.LightColor = Color.FromArgb(28, 53, 94);
            logoutbtn.Location = new Point(50, 1228);
            logoutbtn.MinimumSize = new Size(1, 1);
            logoutbtn.Name = "logoutbtn";
            logoutbtn.Radius = 30;
            logoutbtn.RectColor = Color.FromArgb(202, 161, 45);
            logoutbtn.RectDisableColor = SystemColors.ActiveCaptionText;
            logoutbtn.RectSides = ToolStripStatusLabelBorderSides.None;
            logoutbtn.Size = new Size(300, 76);
            logoutbtn.TabIndex = 2;
            logoutbtn.Text = "Logout";
            logoutbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            logoutbtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // Cardbtn
            // 
            Cardbtn.AllowDrop = true;
            Cardbtn.BackColor = Color.Transparent;
            Cardbtn.BackgroundImage = (Image)resources.GetObject("Cardbtn.BackgroundImage");
            Cardbtn.BackgroundImageLayout = ImageLayout.Zoom;
            Cardbtn.DialogResult = DialogResult.Yes;
            Cardbtn.FillColor = Color.FromArgb(202, 161, 45);
            Cardbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            Cardbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            Cardbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            Cardbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            Cardbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cardbtn.ForeColor = Color.FromArgb(28, 53, 94);
            Cardbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            Cardbtn.LightColor = Color.FromArgb(28, 53, 94);
            Cardbtn.Location = new Point(38, 549);
            Cardbtn.MinimumSize = new Size(1, 1);
            Cardbtn.Name = "Cardbtn";
            Cardbtn.Radius = 30;
            Cardbtn.RectColor = Color.FromArgb(202, 161, 45);
            Cardbtn.RectDisableColor = SystemColors.ActiveCaptionText;
            Cardbtn.RectSides = ToolStripStatusLabelBorderSides.None;
            Cardbtn.Size = new Size(300, 76);
            Cardbtn.TabIndex = 2;
            Cardbtn.Text = "Card";
            Cardbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            Cardbtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // Historybtn
            // 
            Historybtn.AllowDrop = true;
            Historybtn.BackColor = Color.Transparent;
            Historybtn.BackgroundImage = (Image)resources.GetObject("Historybtn.BackgroundImage");
            Historybtn.BackgroundImageLayout = ImageLayout.Zoom;
            Historybtn.DialogResult = DialogResult.Yes;
            Historybtn.FillColor = Color.FromArgb(202, 161, 45);
            Historybtn.FillColor2 = Color.FromArgb(202, 161, 45);
            Historybtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            Historybtn.FillPressColor = Color.FromArgb(202, 161, 45);
            Historybtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            Historybtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Historybtn.ForeColor = Color.FromArgb(28, 53, 94);
            Historybtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            Historybtn.LightColor = Color.FromArgb(28, 53, 94);
            Historybtn.Location = new Point(38, 444);
            Historybtn.MinimumSize = new Size(1, 1);
            Historybtn.Name = "Historybtn";
            Historybtn.Radius = 30;
            Historybtn.RectColor = Color.FromArgb(202, 161, 45);
            Historybtn.RectDisableColor = SystemColors.ActiveCaptionText;
            Historybtn.RectSides = ToolStripStatusLabelBorderSides.None;
            Historybtn.Size = new Size(300, 76);
            Historybtn.TabIndex = 2;
            Historybtn.Text = "History";
            Historybtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            Historybtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // Mywalletbtn
            // 
            Mywalletbtn.AllowDrop = true;
            Mywalletbtn.BackColor = Color.Transparent;
            Mywalletbtn.BackgroundImage = (Image)resources.GetObject("Mywalletbtn.BackgroundImage");
            Mywalletbtn.BackgroundImageLayout = ImageLayout.Zoom;
            Mywalletbtn.DialogResult = DialogResult.Yes;
            Mywalletbtn.FillColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Mywalletbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.LightColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.Location = new Point(38, 339);
            Mywalletbtn.MinimumSize = new Size(1, 1);
            Mywalletbtn.Name = "Mywalletbtn";
            Mywalletbtn.Radius = 30;
            Mywalletbtn.RectColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.RectDisableColor = SystemColors.ActiveCaptionText;
            Mywalletbtn.RectSides = ToolStripStatusLabelBorderSides.None;
            Mywalletbtn.Size = new Size(300, 76);
            Mywalletbtn.TabIndex = 2;
            Mywalletbtn.Text = "My Wallet";
            Mywalletbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            Mywalletbtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // dashboardbtn
            // 
            dashboardbtn.AllowDrop = true;
            dashboardbtn.BackColor = Color.Transparent;
            dashboardbtn.BackgroundImage = (Image)resources.GetObject("dashboardbtn.BackgroundImage");
            dashboardbtn.BackgroundImageLayout = ImageLayout.Zoom;
            dashboardbtn.DialogResult = DialogResult.Yes;
            dashboardbtn.FillColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            dashboardbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboardbtn.ForeColor = Color.FromArgb(28, 53, 94);
            dashboardbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            dashboardbtn.LightColor = Color.FromArgb(28, 53, 94);
            dashboardbtn.Location = new Point(38, 237);
            dashboardbtn.MinimumSize = new Size(1, 1);
            dashboardbtn.Name = "dashboardbtn";
            dashboardbtn.Radius = 30;
            dashboardbtn.RectColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.RectDisableColor = SystemColors.ActiveCaptionText;
            dashboardbtn.RectSides = ToolStripStatusLabelBorderSides.None;
            dashboardbtn.Size = new Size(300, 76);
            dashboardbtn.TabIndex = 2;
            dashboardbtn.Text = "Dashboard";
            dashboardbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            dashboardbtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(202, 161, 45);
            label1.Location = new Point(96, 56);
            label1.Name = "label1";
            label1.Size = new Size(191, 47);
            label1.TabIndex = 0;
            label1.Text = "PayPocket";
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
            pnlMain.Controls.Add(uiPanel1);
            pnlMain.Controls.Add(roundedPanel1);
            pnlMain.Controls.Add(CreateCardBtn);
            pnlMain.Controls.Add(label2);
            pnlMain.Controls.Add(bigLabel1);
            pnlMain.ForeColor = Color.DimGray;
            pnlMain.Location = new Point(283, 1);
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
            // uiPanel1
            // 
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(605, 34);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Size = new Size(270, 180);
            uiPanel1.TabIndex = 24;
            uiPanel1.Text = "uiPanel1";
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // CardFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1351, 641);
            Controls.Add(pnlMain);
            Controls.Add(SidePanel);
            Margin = new Padding(2);
            Name = "CardFrm";
            Text = "CardFrm";
            Load += NewCardFrm_Load;
            SidePanel.ResumeLayout(false);
            SidePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            CardPanel.ResumeLayout(false);
            CardPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel SidePanel;
        private PictureBox pictureBox2;
        private Sunny.UI.UIButton logoutbtn;
        private Sunny.UI.UIButton Cardbtn;
        private Sunny.UI.UIButton Historybtn;
        private Sunny.UI.UIButton Mywalletbtn;
        private Sunny.UI.UIButton dashboardbtn;
        private Label label1;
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
        private Sunny.UI.UIPanel uiPanel1;
    }
}