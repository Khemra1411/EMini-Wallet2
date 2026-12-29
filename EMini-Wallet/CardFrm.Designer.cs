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
            bigLabel1 = new Label();
            label2 = new Label();
            pnlMain = new Panel();
            uiButton5 = new Sunny.UI.UIButton();
            flowCards = new FlowLayoutPanel();
            CreateCard_BTN = new Sunny.UI.UIButton();
            mainCard = new CardControl();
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
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).BeginInit();
            SuspendLayout();
            // 
            // bigLabel1
            // 
            bigLabel1.AutoSize = true;
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bigLabel1.ForeColor = Color.Black;
            bigLabel1.Location = new Point(36, 28);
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
            label2.Location = new Point(39, 76);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(351, 17);
            label2.TabIndex = 1;
            label2.Text = "Manage virtual and physical cards linked to your wallets.";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.WhiteSmoke;
            pnlMain.Controls.Add(uiButton5);
            pnlMain.Controls.Add(flowCards);
            pnlMain.Controls.Add(CreateCard_BTN);
            pnlMain.Controls.Add(mainCard);
            pnlMain.Controls.Add(label2);
            pnlMain.Controls.Add(bigLabel1);
            pnlMain.ForeColor = Color.DimGray;
            pnlMain.Location = new Point(252, 0);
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
            flowCards.Location = new Point(40, 372);
            flowCards.Name = "flowCards";
            flowCards.Size = new Size(1016, 234);
            flowCards.TabIndex = 48;
            // 
            // CreateCard_BTN
            // 
            CreateCard_BTN.BackColor = Color.Transparent;
            CreateCard_BTN.FillColor = Color.FromArgb(28, 53, 94);
            CreateCard_BTN.FillHoverColor = Color.LightSlateGray;
            CreateCard_BTN.FillPressColor = Color.LightSlateGray;
            CreateCard_BTN.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CreateCard_BTN.Location = new Point(858, 51);
            CreateCard_BTN.MinimumSize = new Size(1, 1);
            CreateCard_BTN.Name = "CreateCard_BTN";
            CreateCard_BTN.Radius = 16;
            CreateCard_BTN.RectColor = Color.WhiteSmoke;
            CreateCard_BTN.RectHoverColor = Color.WhiteSmoke;
            CreateCard_BTN.RectPressColor = Color.WhiteSmoke;
            CreateCard_BTN.Size = new Size(174, 44);
            CreateCard_BTN.TabIndex = 47;
            CreateCard_BTN.Text = "+  Create card";
            CreateCard_BTN.TipsFont = new Font("Microsoft Sans Serif", 9F);
            CreateCard_BTN.Click += CreateCard_BTN_Click;
            // 
            // Main card
            mainCard.Location = new Point(40, 122);
            mainCard.Name = "mainCard";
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
            uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label bigLabel1;
        private Label label2;
        private Panel pnlMain;
        private CardControl mainCard;
        private Sunny.UI.UIContextMenuStrip uiContextMenuStrip1;
        private Sunny.UI.UIButton CreateCard_BTN;
        private FlowLayoutPanel flowCards;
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
