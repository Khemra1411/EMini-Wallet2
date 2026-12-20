namespace EMini_Wallet
{
    partial class MyWalletFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyWalletFrm));
            SidePanel = new Sunny.UI.UIPanel();
            pictureBox2 = new PictureBox();
            logoutbtn = new Sunny.UI.UIButton();
            Cardbtn = new Sunny.UI.UIButton();
            Historybtn = new Sunny.UI.UIButton();
            Mywalletbtn = new Sunny.UI.UIButton();
            dashboardbtn = new Sunny.UI.UIButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            uiPanel1 = new Sunny.UI.UIPanel();
            pictureBox1 = new PictureBox();
            uiButton1 = new Sunny.UI.UIButton();
            uiButton2 = new Sunny.UI.UIButton();
            depositbtn = new Sunny.UI.UIButton();
            uiTextBox1 = new Sunny.UI.UITextBox();
            uiLabel4 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            SidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            SidePanel.Location = new Point(0, 0);
            SidePanel.Margin = new Padding(4, 5, 4, 5);
            SidePanel.MinimumSize = new Size(1, 1);
            SidePanel.Name = "SidePanel";
            SidePanel.RectColor = Color.Transparent;
            SidePanel.Size = new Size(405, 1393);
            SidePanel.TabIndex = 0;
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
            logoutbtn.Location = new Point(76, 1228);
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
            Mywalletbtn.FillColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Mywalletbtn.ForeColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.LightColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.Location = new Point(38, 339);
            Mywalletbtn.MinimumSize = new Size(1, 1);
            Mywalletbtn.Name = "Mywalletbtn";
            Mywalletbtn.Radius = 30;
            Mywalletbtn.RectColor = Color.FromArgb(202, 161, 45);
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
            label1.Size = new Size(280, 70);
            label1.TabIndex = 0;
            label1.Text = "PayPocket";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ControlLightLight;
            label2.Font = new Font("Franklin Gothic Medium", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(28, 53, 94);
            label2.Location = new Point(461, 59);
            label2.Name = "label2";
            label2.Size = new Size(291, 70);
            label2.TabIndex = 1;
            label2.Text = "My wallets";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlLightLight;
            label3.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(474, 129);
            label3.Name = "label3";
            label3.Size = new Size(449, 30);
            label3.TabIndex = 1;
            label3.Text = "Manager the wallet linked to your account";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(pictureBox1);
            uiPanel1.Controls.Add(uiButton1);
            uiPanel1.Controls.Add(uiButton2);
            uiPanel1.Controls.Add(depositbtn);
            uiPanel1.Controls.Add(uiTextBox1);
            uiPanel1.Controls.Add(uiLabel4);
            uiPanel1.Controls.Add(uiLabel3);
            uiPanel1.Controls.Add(uiLabel2);
            uiPanel1.Controls.Add(uiLabel1);
            uiPanel1.FillColor = Color.Transparent;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(485, 213);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 16;
            uiPanel1.RectColor = Color.FromArgb(226, 232, 240);
            uiPanel1.Size = new Size(745, 359);
            uiPanel1.TabIndex = 3;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(32, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 61);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // uiButton1
            // 
            uiButton1.FillColor = Color.White;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton1.ForeColor = Color.FromArgb(28, 53, 94);
            uiButton1.Location = new Point(402, 247);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 20;
            uiButton1.RectColor = Color.FromArgb(28, 53, 94);
            uiButton1.Size = new Size(150, 71);
            uiButton1.TabIndex = 6;
            uiButton1.Text = "Withdraw";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton2
            // 
            uiButton2.FillColor = Color.White;
            uiButton2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton2.ForeColor = Color.FromArgb(28, 53, 94);
            uiButton2.Location = new Point(221, 247);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Radius = 20;
            uiButton2.RectColor = Color.FromArgb(28, 53, 94);
            uiButton2.Size = new Size(150, 71);
            uiButton2.TabIndex = 6;
            uiButton2.Text = "Transfer";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // depositbtn
            // 
            depositbtn.FillColor = Color.FromArgb(28, 53, 94);
            depositbtn.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            depositbtn.Location = new Point(44, 247);
            depositbtn.MinimumSize = new Size(1, 1);
            depositbtn.Name = "depositbtn";
            depositbtn.Radius = 20;
            depositbtn.RectColor = Color.FromArgb(28, 53, 94);
            depositbtn.Size = new Size(150, 71);
            depositbtn.TabIndex = 6;
            depositbtn.Text = "Deposit";
            depositbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            depositbtn.Click += depositbtn_Click;
            // 
            // uiTextBox1
            // 
            uiTextBox1.BackColor = SystemColors.ButtonHighlight;
            uiTextBox1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiTextBox1.ForeColor = Color.Black;
            uiTextBox1.ForeDisableColor = Color.White;
            uiTextBox1.ForeReadOnlyColor = Color.Black;
            uiTextBox1.ImeMode = ImeMode.Disable;
            uiTextBox1.Location = new Point(44, 148);
            uiTextBox1.Margin = new Padding(4, 5, 4, 5);
            uiTextBox1.MinimumSize = new Size(1, 16);
            uiTextBox1.Name = "uiTextBox1";
            uiTextBox1.Padding = new Padding(5);
            uiTextBox1.Radius = 15;
            uiTextBox1.ReadOnly = true;
            uiTextBox1.RectColor = Color.White;
            uiTextBox1.RectDisableColor = Color.White;
            uiTextBox1.RectReadOnlyColor = Color.White;
            uiTextBox1.ScrollBarBackColor = Color.Transparent;
            uiTextBox1.ScrollBarStyleInherited = false;
            uiTextBox1.ShowText = false;
            uiTextBox1.Size = new Size(216, 74);
            uiTextBox1.TabIndex = 5;
            uiTextBox1.Text = "$150.67";
            uiTextBox1.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox1.Watermark = "";
            uiTextBox1.WatermarkActiveColor = Color.Transparent;
            uiTextBox1.WatermarkColor = Color.Transparent;
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.FromArgb(236, 253, 245);
            uiLabel4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.FromArgb(16, 185, 129);
            uiLabel4.Location = new Point(625, 28);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(77, 30);
            uiLabel4.TabIndex = 4;
            uiLabel4.Text = "Active";
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.Gray;
            uiLabel3.Location = new Point(41, 103);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(117, 30);
            uiLabel3.TabIndex = 4;
            uiLabel3.Text = "Balance";
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel2.Location = new Point(113, 57);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(45, 30);
            uiLabel2.TabIndex = 1;
            uiLabel2.Text = "USD";
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(110, 28);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(150, 30);
            uiLabel1.TabIndex = 1;
            uiLabel1.Text = "Main Wallet";
            // 
            // MyWalletFrm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(2041, 1381);
            Controls.Add(uiPanel1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(SidePanel);
            ForeColor = Color.Blue;
            FormScreenCaptureMode = ScreenCaptureMode.HideContent;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MyWalletFrm";
            Text = "MyWalletForm";
            SidePanel.ResumeLayout(false);
            SidePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Sunny.UI.UIPanel SidePanel;
        private Label label1;
        private Sunny.UI.UIButton dashboardbtn;
        private Sunny.UI.UIButton logoutbtn;
        private Sunny.UI.UIButton Cardbtn;
        private Sunny.UI.UIButton Historybtn;
        private Sunny.UI.UIButton Mywalletbtn;
        private Label label2;
        private Label label3;
        private ContextMenuStrip contextMenuStrip1;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UITextBox uiTextBox1;
        private Sunny.UI.UIButton depositbtn;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIButton uiButton2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}