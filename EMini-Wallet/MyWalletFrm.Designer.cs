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
            contextMenuStrip1 = new ContextMenuStrip(components);
            uiContextMenuStrip1 = new Sunny.UI.UIContextMenuStrip(components);
            roundedPictureBox1 = new EMini_Wallet.Customcontrol.RoundedPictureBox();
            uiButton4 = new Sunny.UI.UIButton();
            uiButton5 = new Sunny.UI.UIButton();
            uiButton6 = new Sunny.UI.UIButton();
            uiButton7 = new Sunny.UI.UIButton();
            uiLabel4 = new Sunny.UI.UILabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiButton12 = new Sunny.UI.UIButton();
            uiPanel2 = new Sunny.UI.UIPanel();
            uiButton8 = new Sunny.UI.UIButton();
            flowWallets = new FlowLayoutPanel();
            mainWallet = new WalletControl();
            AddWallet_Btn = new Sunny.UI.UIButton();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).BeginInit();
            uiPanel1.SuspendLayout();
            uiPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // uiContextMenuStrip1
            // 
            uiContextMenuStrip1.BackColor = Color.FromArgb(243, 249, 255);
            uiContextMenuStrip1.Font = new Font("Microsoft Sans Serif", 12F);
            uiContextMenuStrip1.ImageScalingSize = new Size(24, 24);
            uiContextMenuStrip1.Name = "uiContextMenuStrip1";
            uiContextMenuStrip1.Size = new Size(61, 4);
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
            uiButton4.RectPressColor = Color.Transparent;
            uiButton4.Size = new Size(252, 40);
            uiButton4.TabIndex = 8;
            uiButton4.Text = "Card";
            uiButton4.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton4.TipsForeColor = Color.Transparent;
            uiButton4.Click += uiButton4_Click;
            // 
            // uiButton5
            // 
            uiButton5.FillColor = Color.FromArgb(28, 53, 94);
            uiButton5.FillHoverColor = Color.Gold;
            uiButton5.FillPressColor = Color.Gold;
            uiButton5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton5.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton5.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton5.Location = new Point(0, 254);
            uiButton5.MinimumSize = new Size(1, 1);
            uiButton5.Name = "uiButton5";
            uiButton5.Radius = 15;
            uiButton5.RectColor = Color.Transparent;
            uiButton5.RectHoverColor = Color.Transparent;
            uiButton5.RectPressColor = Color.Transparent;
            uiButton5.Size = new Size(252, 40);
            uiButton5.TabIndex = 8;
            uiButton5.Text = "History";
            uiButton5.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton5.TipsForeColor = Color.Transparent;
            uiButton5.Click += uiButton5_Click;
            // 
            // uiButton6
            // 
            uiButton6.FillColor = Color.Gold;
            uiButton6.FillHoverColor = Color.Gold;
            uiButton6.FillPressColor = Color.Gold;
            uiButton6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton6.ForeColor = Color.FromArgb(28, 53, 94);
            uiButton6.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton6.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton6.Location = new Point(0, 194);
            uiButton6.MinimumSize = new Size(1, 1);
            uiButton6.Name = "uiButton6";
            uiButton6.Radius = 15;
            uiButton6.RectColor = Color.Transparent;
            uiButton6.RectHoverColor = Color.Transparent;
            uiButton6.RectPressColor = Color.Transparent;
            uiButton6.Size = new Size(252, 40);
            uiButton6.TabIndex = 8;
            uiButton6.Text = "My Wallet";
            uiButton6.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton6.TipsForeColor = Color.Transparent;
            // 
            // uiButton7
            // 
            uiButton7.FillColor = Color.FromArgb(28, 53, 94);
            uiButton7.FillHoverColor = Color.Gold;
            uiButton7.FillPressColor = Color.Gold;
            uiButton7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton7.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton7.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton7.Location = new Point(0, 134);
            uiButton7.MinimumSize = new Size(1, 1);
            uiButton7.Name = "uiButton7";
            uiButton7.Radius = 15;
            uiButton7.RectColor = Color.Transparent;
            uiButton7.RectHoverColor = Color.Transparent;
            uiButton7.RectPressColor = Color.Transparent;
            uiButton7.Size = new Size(252, 40);
            uiButton7.TabIndex = 8;
            uiButton7.Text = "Dashboard";
            uiButton7.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton7.TipsForeColor = Color.Transparent;
            uiButton7.Click += uiButton7_Click;
            // 
            // uiLabel4
            // 
            uiLabel4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.Gold;
            uiLabel4.Location = new Point(72, 53);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(127, 35);
            uiLabel4.TabIndex = 7;
            uiLabel4.Text = "PayPocket";
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.FromArgb(28, 53, 94);
            uiPanel1.Controls.Add(roundedPictureBox1);
            uiPanel1.Controls.Add(uiButton12);
            uiPanel1.Controls.Add(uiButton4);
            uiPanel1.Controls.Add(uiButton5);
            uiPanel1.Controls.Add(uiButton6);
            uiPanel1.Controls.Add(uiButton7);
            uiPanel1.Controls.Add(uiLabel4);
            uiPanel1.Dock = DockStyle.Left;
            uiPanel1.FillColor = Color.FromArgb(28, 53, 94);
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(0, 0);
            uiPanel1.Margin = new Padding(6, 8, 6, 8);
            uiPanel1.MaximumSize = new Size(429, 0);
            uiPanel1.MinimumSize = new Size(200, 0);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(252, 637);
            uiPanel1.TabIndex = 7;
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
            uiButton12.RectPressColor = Color.Transparent;
            uiButton12.Size = new Size(252, 40);
            uiButton12.TabIndex = 8;
            uiButton12.Text = "Log out";
            uiButton12.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton12.TipsForeColor = Color.Transparent;
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(uiButton8);
            uiPanel2.Controls.Add(flowWallets);
            uiPanel2.Controls.Add(mainWallet);
            uiPanel2.Controls.Add(AddWallet_Btn);
            uiPanel2.Controls.Add(label3);
            uiPanel2.Controls.Add(label2);
            uiPanel2.FillColor = Color.WhiteSmoke;
            uiPanel2.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel2.Location = new Point(252, 0);
            uiPanel2.Margin = new Padding(6, 8, 6, 8);
            uiPanel2.MinimumSize = new Size(1, 2);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.RectColor = Color.Transparent;
            uiPanel2.Size = new Size(1095, 637);
            uiPanel2.TabIndex = 8;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
            uiPanel2.Click += uiPanel2_Click;
            // 
            // uiButton8
            // 
            uiButton8.BackColor = Color.Transparent;
            uiButton8.BackgroundImage = (Image)resources.GetObject("uiButton8.BackgroundImage");
            uiButton8.BackgroundImageLayout = ImageLayout.Stretch;
            uiButton8.FillColor = Color.Transparent;
            uiButton8.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton8.Location = new Point(1042, 12);
            uiButton8.MinimumSize = new Size(1, 1);
            uiButton8.Name = "uiButton8";
            uiButton8.RectColor = Color.Transparent;
            uiButton8.RectHoverColor = Color.WhiteSmoke;
            uiButton8.RectPressColor = Color.WhiteSmoke;
            uiButton8.Size = new Size(25, 25);
            uiButton8.TabIndex = 30;
            uiButton8.Click += uiButton8_Click_1;
            uiButton8.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // flowWallets
            // 
            flowWallets.AutoScroll = true;
            flowWallets.BackColor = Color.Transparent;
            flowWallets.FlowDirection = FlowDirection.TopDown;
            flowWallets.Location = new Point(40, 286);
            flowWallets.Margin = new Padding(4, 5, 4, 5);
            flowWallets.MinimumSize = new Size(1, 1);
            flowWallets.Name = "flowWallets";
            flowWallets.Size = new Size(1016, 316);
            flowWallets.TabIndex = 29;
            flowWallets.WrapContents = false;
            // 
            // Main wallet
            mainWallet.Location = new Point(40, 122);
            mainWallet.Name = "mainWallet";
            AddWallet_Btn.Name = "AddWallet_Btn";
            AddWallet_Btn.Text = "+  Add wallet";
            AddWallet_Btn.Location = new Point(858, 51);
            AddWallet_Btn.Size = new Size(174, 44);
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(39, 76);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(398, 28);
            label3.TabIndex = 25;
            label3.Text = "Manage your balances and transfers.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(36, 28);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(200, 48);
            label2.TabIndex = 26;
            label2.Text = "My wallets";
            // 
            // MyWalletFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 252);
            ClientSize = new Size(1347, 637);
            Controls.Add(uiPanel2);
            Controls.Add(uiPanel1);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MyWalletFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My wallets";
            Load += MyWalletFrm_Load;
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).EndInit();
            uiPanel1.ResumeLayout(false);
            uiPanel2.ResumeLayout(false);
            uiPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private ContextMenuStrip contextMenuStrip1;
        private Sunny.UI.UIContextMenuStrip uiContextMenuStrip1;
        private Customcontrol.RoundedPictureBox roundedPictureBox1;
        private Sunny.UI.UIButton uiButton4;
        private Sunny.UI.UIButton uiButton5;
        private Sunny.UI.UIButton uiButton6;
        private Sunny.UI.UIButton uiButton7;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIButton uiButton12;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UIButton uiButton8;
        private FlowLayoutPanel flowWallets;
        private WalletControl mainWallet;
        private Sunny.UI.UIButton AddWallet_Btn;
        private Label label3;
        private Label label2;
    }
}