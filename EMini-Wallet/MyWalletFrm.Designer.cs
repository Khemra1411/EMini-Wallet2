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
            label2 = new Label();
            label3 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            MainWallet_Panel = new Sunny.UI.UIPanel();
            uiButton3 = new Sunny.UI.UIButton();
            uiTextBox1 = new Sunny.UI.UITextBox();
            uiButton1 = new Sunny.UI.UIButton();
            pictureBox1 = new PictureBox();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            uiButton2 = new Sunny.UI.UIButton();
            depositbtn = new Sunny.UI.UIButton();
            uiContextMenuStrip1 = new Sunny.UI.UIContextMenuStrip(components);
            uiPanel2 = new Sunny.UI.UIPanel();
            uiButton12 = new Sunny.UI.UIButton();
            uiButton4 = new Sunny.UI.UIButton();
            uiButton5 = new Sunny.UI.UIButton();
            uiButton6 = new Sunny.UI.UIButton();
            uiButton7 = new Sunny.UI.UIButton();
            uiLabel4 = new Sunny.UI.UILabel();
            pictureBox2 = new PictureBox();
            uiPanel3 = new Sunny.UI.UIPanel();
            AddWallet_Btn = new Sunny.UI.UIButton();
            label4 = new Label();
            label1 = new Label();
            flowWallets = new Sunny.UI.UIFlowLayoutPanel();
            MainWallet_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            uiPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            uiPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(28, 53, 94);
            label2.Location = new Point(283, 25);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(209, 50);
            label2.TabIndex = 1;
            label2.Text = "My wallets";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Gray;
            label3.Location = new Point(290, 74);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(301, 21);
            label3.TabIndex = 1;
            label3.Text = "Manager the wallet linked to your account";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // MainWallet_Panel
            // 
            MainWallet_Panel.BackColor = Color.White;
            MainWallet_Panel.Controls.Add(uiButton3);
            MainWallet_Panel.Controls.Add(uiTextBox1);
            MainWallet_Panel.Controls.Add(uiButton1);
            MainWallet_Panel.Controls.Add(pictureBox1);
            MainWallet_Panel.Controls.Add(uiLabel3);
            MainWallet_Panel.Controls.Add(uiLabel2);
            MainWallet_Panel.Controls.Add(uiLabel1);
            MainWallet_Panel.Controls.Add(uiButton2);
            MainWallet_Panel.Controls.Add(depositbtn);
            MainWallet_Panel.FillColor = Color.White;
            MainWallet_Panel.Font = new Font("Microsoft Sans Serif", 12F);
            MainWallet_Panel.Location = new Point(291, 112);
            MainWallet_Panel.Margin = new Padding(4, 5, 4, 5);
            MainWallet_Panel.MinimumSize = new Size(1, 1);
            MainWallet_Panel.Name = "MainWallet_Panel";
            MainWallet_Panel.Radius = 16;
            MainWallet_Panel.RectColor = Color.Gray;
            MainWallet_Panel.Size = new Size(491, 226);
            MainWallet_Panel.TabIndex = 3;
            MainWallet_Panel.Text = null;
            MainWallet_Panel.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiButton3
            // 
            uiButton3.FillColor = Color.FromArgb(220, 252, 231);
            uiButton3.FillHoverColor = Color.FromArgb(220, 252, 231);
            uiButton3.FillPressColor = Color.FromArgb(220, 252, 231);
            uiButton3.FillSelectedColor = Color.FromArgb(220, 252, 231);
            uiButton3.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton3.ForeColor = Color.FromArgb(4, 120, 87);
            uiButton3.ForeHoverColor = Color.FromArgb(4, 120, 87);
            uiButton3.ForePressColor = Color.FromArgb(4, 120, 87);
            uiButton3.Location = new Point(399, 22);
            uiButton3.MinimumSize = new Size(1, 1);
            uiButton3.Name = "uiButton3";
            uiButton3.Radius = 20;
            uiButton3.RectColor = Color.FromArgb(220, 252, 231);
            uiButton3.RectHoverColor = Color.FromArgb(220, 252, 231);
            uiButton3.RectPressColor = Color.FromArgb(220, 252, 231);
            uiButton3.Size = new Size(74, 26);
            uiButton3.TabIndex = 7;
            uiButton3.Text = "Active";
            uiButton3.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton3.Click += uiButton3_Click;
            // 
            // uiTextBox1
            // 
            uiTextBox1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiTextBox1.ForeColor = Color.Black;
            uiTextBox1.Location = new Point(36, 103);
            uiTextBox1.Margin = new Padding(4, 5, 4, 5);
            uiTextBox1.MinimumSize = new Size(1, 16);
            uiTextBox1.Name = "uiTextBox1";
            uiTextBox1.Padding = new Padding(5);
            uiTextBox1.RectColor = Color.White;
            uiTextBox1.ShowText = false;
            uiTextBox1.Size = new Size(150, 43);
            uiTextBox1.TabIndex = 6;
            uiTextBox1.Text = "$150.09";
            uiTextBox1.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox1.Watermark = "";
            // 
            // uiButton1
            // 
            uiButton1.FillColor = Color.White;
            uiButton1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            uiButton1.ForeColor = Color.Black;
            uiButton1.Location = new Point(220, 164);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 20;
            uiButton1.RectColor = Color.FromArgb(28, 53, 94);
            uiButton1.Size = new Size(95, 42);
            uiButton1.TabIndex = 6;
            uiButton1.Text = "Withdraw";
            uiButton1.TipsFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(39, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(51, 43);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.Gray;
            uiLabel3.Location = new Point(39, 78);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(117, 30);
            uiLabel3.TabIndex = 4;
            uiLabel3.Text = "Balance";
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel2.Location = new Point(111, 49);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(45, 14);
            uiLabel2.TabIndex = 1;
            uiLabel2.Text = "USD";
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(108, 26);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(97, 22);
            uiLabel1.TabIndex = 1;
            uiLabel1.Text = "Main Wallet";
            // 
            // uiButton2
            // 
            uiButton2.FillColor = Color.White;
            uiButton2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            uiButton2.ForeColor = Color.Black;
            uiButton2.Location = new Point(127, 164);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Radius = 20;
            uiButton2.RectColor = Color.FromArgb(28, 53, 94);
            uiButton2.Size = new Size(78, 42);
            uiButton2.TabIndex = 6;
            uiButton2.Text = "Transfer";
            uiButton2.TipsFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            uiButton2.Click += uiButton2_Click;
            // 
            // depositbtn
            // 
            depositbtn.FillColor = Color.FromArgb(28, 53, 94);
            depositbtn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            depositbtn.Location = new Point(39, 164);
            depositbtn.MinimumSize = new Size(1, 1);
            depositbtn.Name = "depositbtn";
            depositbtn.Radius = 20;
            depositbtn.RectColor = Color.FromArgb(28, 53, 94);
            depositbtn.Size = new Size(78, 42);
            depositbtn.TabIndex = 6;
            depositbtn.Text = "Deposit";
            depositbtn.TipsFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            depositbtn.Click += depositbtn_Click;
            // 
            // uiContextMenuStrip1
            // 
            uiContextMenuStrip1.BackColor = Color.FromArgb(243, 249, 255);
            uiContextMenuStrip1.Font = new Font("Microsoft Sans Serif", 12F);
            uiContextMenuStrip1.Name = "uiContextMenuStrip1";
            uiContextMenuStrip1.Size = new Size(61, 4);
            // 
            // uiPanel2
            // 
            uiPanel2.BackColor = Color.FromArgb(28, 53, 94);
            uiPanel2.Controls.Add(uiButton12);
            uiPanel2.Controls.Add(uiButton4);
            uiPanel2.Controls.Add(uiButton5);
            uiPanel2.Controls.Add(uiButton6);
            uiPanel2.Controls.Add(uiButton7);
            uiPanel2.Controls.Add(uiLabel4);
            uiPanel2.Controls.Add(pictureBox2);
            uiPanel2.Dock = DockStyle.Left;
            uiPanel2.FillColor = Color.FromArgb(28, 53, 94);
            uiPanel2.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel2.Location = new Point(0, 0);
            uiPanel2.Margin = new Padding(4, 5, 4, 5);
            uiPanel2.MaximumSize = new Size(300, 0);
            uiPanel2.MinimumSize = new Size(200, 0);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.RectColor = Color.Transparent;
            uiPanel2.Size = new Size(252, 637);
            uiPanel2.TabIndex = 4;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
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
            uiButton5.Size = new Size(252, 40);
            uiButton5.TabIndex = 8;
            uiButton5.Text = "History";
            uiButton5.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton5.TipsForeColor = Color.Transparent;
            // 
            // uiButton6
            // 
            uiButton6.FillColor = Color.FromArgb(28, 53, 94);
            uiButton6.FillHoverColor = Color.Gold;
            uiButton6.FillPressColor = Color.Gold;
            uiButton6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton6.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton6.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton6.Location = new Point(0, 194);
            uiButton6.MinimumSize = new Size(1, 1);
            uiButton6.Name = "uiButton6";
            uiButton6.Radius = 15;
            uiButton6.RectColor = Color.Transparent;
            uiButton6.RectHoverColor = Color.Transparent;
            uiButton6.Size = new Size(252, 40);
            uiButton6.TabIndex = 8;
            uiButton6.Text = "My Wallet";
            uiButton6.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton6.TipsForeColor = Color.Transparent;
            // 
            // uiButton7
            // 
            uiButton7.FillColor = Color.Gold;
            uiButton7.FillHoverColor = Color.Gold;
            uiButton7.FillPressColor = Color.Gold;
            uiButton7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton7.ForeColor = Color.FromArgb(28, 53, 94);
            uiButton7.ForeHoverColor = Color.FromArgb(28, 53, 94);
            uiButton7.ForePressColor = Color.FromArgb(28, 53, 94);
            uiButton7.Location = new Point(0, 134);
            uiButton7.MinimumSize = new Size(1, 1);
            uiButton7.Name = "uiButton7";
            uiButton7.Radius = 15;
            uiButton7.RectColor = Color.Transparent;
            uiButton7.RectHoverColor = Color.Transparent;
            uiButton7.Size = new Size(252, 40);
            uiButton7.TabIndex = 8;
            uiButton7.Text = "Dashboard";
            uiButton7.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton7.TipsForeColor = Color.Transparent;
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
            // uiPanel3
            // 
            uiPanel3.Controls.Add(AddWallet_Btn);
            uiPanel3.Controls.Add(label4);
            uiPanel3.Controls.Add(label1);
            uiPanel3.FillColor = SystemColors.ButtonFace;
            uiPanel3.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel3.ForeColor = Color.White;
            uiPanel3.Location = new Point(805, 112);
            uiPanel3.Margin = new Padding(4, 5, 4, 5);
            uiPanel3.MinimumSize = new Size(1, 1);
            uiPanel3.Name = "uiPanel3";
            uiPanel3.Radius = 16;
            uiPanel3.RectColor = Color.Gray;
            uiPanel3.Size = new Size(491, 226);
            uiPanel3.TabIndex = 5;
            uiPanel3.Text = null;
            uiPanel3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // AddWallet_Btn
            // 
            AddWallet_Btn.BackColor = Color.Transparent;
            AddWallet_Btn.FillColor = Color.White;
            AddWallet_Btn.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddWallet_Btn.ForeColor = Color.Black;
            AddWallet_Btn.Location = new Point(220, 58);
            AddWallet_Btn.MinimumSize = new Size(1, 1);
            AddWallet_Btn.Name = "AddWallet_Btn";
            AddWallet_Btn.Radius = 50;
            AddWallet_Btn.RectColor = Color.Gray;
            AddWallet_Btn.Size = new Size(50, 50);
            AddWallet_Btn.TabIndex = 0;
            AddWallet_Btn.Text = "+";
            AddWallet_Btn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            AddWallet_Btn.Click += uiButton8_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Gray;
            label4.Location = new Point(133, 132);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(251, 21);
            label4.TabIndex = 1;
            label4.Text = "Create a wallet in another currency";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(183, 111);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(128, 21);
            label1.TabIndex = 1;
            label1.Text = "Add a new wallet";
            // 
            // flowWallets
            // 
            flowWallets.AutoScroll = false;
            flowWallets.BackColor = Color.Transparent;
            flowWallets.FillColor = Color.White;
            flowWallets.FlowDirection = FlowDirection.TopDown;
            flowWallets.Font = new Font("Microsoft Sans Serif", 12F);
            flowWallets.Location = new Point(292, 366);
            flowWallets.Margin = new Padding(4, 5, 4, 5);
            flowWallets.MinimumSize = new Size(1, 1);
            flowWallets.Name = "flowWallets";
            flowWallets.Padding = new Padding(2);
            flowWallets.Radius = 16;
            flowWallets.RectColor = Color.Gray;
            flowWallets.ShowText = false;
            flowWallets.Size = new Size(491, 226);
            flowWallets.TabIndex = 6;
            flowWallets.Text = null;
            flowWallets.TextAlignment = ContentAlignment.MiddleCenter;
            flowWallets.WrapContents = false;
            // 
            // MyWalletFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 252);
            ClientSize = new Size(1347, 637);
            Controls.Add(flowWallets);
            Controls.Add(uiPanel3);
            Controls.Add(uiPanel2);
            Controls.Add(MainWallet_Panel);
            Controls.Add(label3);
            Controls.Add(label2);
            ForeColor = Color.Blue;
            Margin = new Padding(2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MyWalletFrm";
            Text = "MyWalletForm";
            Load += MyWalletFrm_Load;
            MainWallet_Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            uiPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            uiPanel3.ResumeLayout(false);
            uiPanel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label label3;
        private ContextMenuStrip contextMenuStrip1;
        private Sunny.UI.UIPanel MainWallet_Panel;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIButton depositbtn;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIButton uiButton2;
        private PictureBox pictureBox1;
        private Sunny.UI.UITextBox uiTextBox1;
        private Sunny.UI.UIContextMenuStrip uiContextMenuStrip1;
        private Sunny.UI.UIButton uiButton3;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UIButton uiButton12;
        private Sunny.UI.UIButton uiButton4;
        private Sunny.UI.UIButton uiButton5;
        private Sunny.UI.UIButton uiButton6;
        private Sunny.UI.UIButton uiButton7;
        private Sunny.UI.UILabel uiLabel4;
        private PictureBox pictureBox2;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UIButton AddWallet_Btn;
        private Label label4;
        private Label label1;
        private Sunny.UI.UIFlowLayoutPanel flowWallets;
    }
}