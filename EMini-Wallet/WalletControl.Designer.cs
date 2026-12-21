namespace EMini_Wallet
{
    partial class WalletControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WalletControl));
            MainWallet_Panel = new Sunny.UI.UIPanel();
            uiButton3 = new Sunny.UI.UIButton();
            txtBalance = new Sunny.UI.UITextBox();
            uiButton1 = new Sunny.UI.UIButton();
            pictureBox1 = new PictureBox();
            uiLabel3 = new Sunny.UI.UILabel();
            lblCurrency = new Sunny.UI.UILabel();
            lblWalletName = new Sunny.UI.UILabel();
            uiButton2 = new Sunny.UI.UIButton();
            depositbtn = new Sunny.UI.UIButton();
            MainWallet_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // MainWallet_Panel
            // 
            MainWallet_Panel.BackColor = Color.White;
            MainWallet_Panel.Controls.Add(uiButton3);
            MainWallet_Panel.Controls.Add(txtBalance);
            MainWallet_Panel.Controls.Add(uiButton1);
            MainWallet_Panel.Controls.Add(pictureBox1);
            MainWallet_Panel.Controls.Add(uiLabel3);
            MainWallet_Panel.Controls.Add(lblCurrency);
            MainWallet_Panel.Controls.Add(lblWalletName);
            MainWallet_Panel.Controls.Add(uiButton2);
            MainWallet_Panel.Controls.Add(depositbtn);
            MainWallet_Panel.FillColor = Color.White;
            MainWallet_Panel.Font = new Font("Microsoft Sans Serif", 12F);
            MainWallet_Panel.Location = new Point(-6, -3);
            MainWallet_Panel.Margin = new Padding(4, 5, 4, 5);
            MainWallet_Panel.MinimumSize = new Size(1, 1);
            MainWallet_Panel.Name = "MainWallet_Panel";
            MainWallet_Panel.Radius = 16;
            MainWallet_Panel.RectColor = Color.Gray;
            MainWallet_Panel.Size = new Size(491, 226);
            MainWallet_Panel.TabIndex = 4;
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
            uiButton3.Location = new Point(397, 22);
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
            // 
            // txtBalance
            // 
            txtBalance.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBalance.ForeColor = Color.Black;
            txtBalance.Location = new Point(36, 103);
            txtBalance.Margin = new Padding(4, 5, 4, 5);
            txtBalance.MinimumSize = new Size(1, 16);
            txtBalance.Name = "txtBalance";
            txtBalance.Padding = new Padding(5);
            txtBalance.RectColor = Color.White;
            txtBalance.ShowText = false;
            txtBalance.Size = new Size(223, 43);
            txtBalance.TabIndex = 6;
            txtBalance.Text = "$150.09";
            txtBalance.TextAlignment = ContentAlignment.MiddleLeft;
            txtBalance.Watermark = "";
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
            uiButton1.Size = new Size(78, 42);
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
            uiLabel3.Size = new Size(171, 30);
            uiLabel3.TabIndex = 4;
            uiLabel3.Text = "Balance";
            // 
            // lblCurrency
            // 
            lblCurrency.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCurrency.ForeColor = Color.FromArgb(48, 48, 48);
            lblCurrency.Location = new Point(111, 49);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(99, 14);
            lblCurrency.TabIndex = 1;
            lblCurrency.Text = "USD";
            // 
            // lblWalletName
            // 
            lblWalletName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWalletName.ForeColor = Color.FromArgb(48, 48, 48);
            lblWalletName.Location = new Point(108, 26);
            lblWalletName.Name = "lblWalletName";
            lblWalletName.Size = new Size(151, 22);
            lblWalletName.TabIndex = 1;
            lblWalletName.Text = "Main Wallet";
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
            // 
            // WalletControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainWallet_Panel);
            Name = "WalletControl";
            Size = new Size(492, 229);
            Load += WalletControl_Load;
            MainWallet_Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel MainWallet_Panel;
        private Sunny.UI.UIButton uiButton3;
        private Sunny.UI.UITextBox txtBalance;
        private Sunny.UI.UIButton uiButton1;
        private PictureBox pictureBox1;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel lblCurrency;
        private Sunny.UI.UILabel lblWalletName;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UIButton depositbtn;
    }
}