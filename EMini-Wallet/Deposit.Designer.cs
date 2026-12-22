namespace EMini_Wallet
{
    partial class Deposit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Deposit));
            uiButton1 = new Sunny.UI.UIButton();
            uiLabel1 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiLabel3 = new Sunny.UI.UILabel();
            cboWallet = new Sunny.UI.UIComboBox();
            uiLabel4 = new Sunny.UI.UILabel();
            txtAmount = new Sunny.UI.UITextBox();
            uiLabel5 = new Sunny.UI.UILabel();
            cboMethod = new Sunny.UI.UIComboBox();
            uiLabel6 = new Sunny.UI.UILabel();
            txtNote = new Sunny.UI.UITextBox();
            btnCancel_Click = new Sunny.UI.UIButton();
            btnConfirm_Click = new Sunny.UI.UIButton();
            SuspendLayout();
            // 
            // uiButton1
            // 
            uiButton1.BackColor = Color.Transparent;
            uiButton1.BackgroundImage = (Image)resources.GetObject("uiButton1.BackgroundImage");
            uiButton1.BackgroundImageLayout = ImageLayout.Stretch;
            uiButton1.FillColor = Color.Transparent;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(368, 34);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.RectColor = Color.Transparent;
            uiButton1.RectHoverColor = Color.WhiteSmoke;
            uiButton1.Size = new Size(25, 25);
            uiButton1.TabIndex = 0;
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.Click += uiButton1_Click_1;
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(33, 29);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(136, 23);
            uiLabel1.TabIndex = 1;
            uiLabel1.Text = "Deposit funds";
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.DimGray;
            uiLabel2.Location = new Point(35, 58);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(253, 20);
            uiLabel2.TabIndex = 2;
            uiLabel2.Text = "Top up one of your PayPocket wallets.";
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.WhiteSmoke;
            uiPanel1.FillColor = Color.WhiteSmoke;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(2, 83);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 1;
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(434, 1);
            uiPanel1.TabIndex = 3;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.Black;
            uiLabel3.Location = new Point(35, 103);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(119, 23);
            uiLabel3.TabIndex = 4;
            uiLabel3.Text = "Destination wallet";
            // 
            // cboWallet
            // 
            cboWallet.DataSource = null;
            cboWallet.FillColor = Color.White;
            cboWallet.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboWallet.ForeColor = Color.Black;
            cboWallet.ItemHoverColor = Color.WhiteSmoke;
            cboWallet.ItemRectColor = Color.WhiteSmoke;
            cboWallet.Items.AddRange(new object[] { "Main Wallet (USD)--$150.67" });
            cboWallet.ItemSelectBackColor = Color.WhiteSmoke;
            cboWallet.ItemSelectForeColor = Color.WhiteSmoke;
            cboWallet.Location = new Point(38, 127);
            cboWallet.Margin = new Padding(4, 5, 4, 5);
            cboWallet.MinimumSize = new Size(63, 0);
            cboWallet.Name = "cboWallet";
            cboWallet.Padding = new Padding(0, 0, 30, 2);
            cboWallet.Radius = 12;
            cboWallet.RectColor = Color.DimGray;
            cboWallet.RectDisableColor = Color.WhiteSmoke;
            cboWallet.Size = new Size(355, 34);
            cboWallet.SymbolSize = 24;
            cboWallet.TabIndex = 5;
            cboWallet.TextAlignment = ContentAlignment.MiddleLeft;
            cboWallet.Watermark = "Main Wallet (USD)--$150.67";
            cboWallet.WatermarkColor = Color.Black;
            // 
            // uiLabel4
            // 
            uiLabel4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.Black;
            uiLabel4.Location = new Point(35, 165);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(74, 22);
            uiLabel4.TabIndex = 4;
            uiLabel4.Text = "Amount";
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAmount.Location = new Point(38, 188);
            txtAmount.Margin = new Padding(4, 5, 4, 5);
            txtAmount.MinimumSize = new Size(1, 16);
            txtAmount.Name = "txtAmount";
            txtAmount.Padding = new Padding(5);
            txtAmount.Radius = 12;
            txtAmount.RectColor = Color.DimGray;
            txtAmount.ShowText = false;
            txtAmount.Size = new Size(355, 34);
            txtAmount.TabIndex = 6;
            txtAmount.TextAlignment = ContentAlignment.MiddleLeft;
            txtAmount.Watermark = "0.00";
            // 
            // uiLabel5
            // 
            uiLabel5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel5.ForeColor = Color.Black;
            uiLabel5.Location = new Point(35, 231);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(119, 23);
            uiLabel5.TabIndex = 4;
            uiLabel5.Text = "Payment method";
            // 
            // cboMethod
            // 
            cboMethod.DataSource = null;
            cboMethod.FillColor = Color.White;
            cboMethod.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboMethod.ForeColor = Color.Black;
            cboMethod.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboMethod.Items.AddRange(new object[] { "Bank Transfer", "Debit Card" });
            cboMethod.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboMethod.Location = new Point(38, 255);
            cboMethod.Margin = new Padding(4, 5, 4, 5);
            cboMethod.MinimumSize = new Size(63, 0);
            cboMethod.Name = "cboMethod";
            cboMethod.Padding = new Padding(0, 0, 30, 2);
            cboMethod.Radius = 12;
            cboMethod.RectColor = Color.DimGray;
            cboMethod.RectDisableColor = Color.WhiteSmoke;
            cboMethod.Size = new Size(355, 34);
            cboMethod.SymbolSize = 24;
            cboMethod.TabIndex = 5;
            cboMethod.TextAlignment = ContentAlignment.MiddleLeft;
            cboMethod.Watermark = "Bank Transfer";
            cboMethod.WatermarkColor = Color.Black;
            // 
            // uiLabel6
            // 
            uiLabel6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel6.ForeColor = Color.Black;
            uiLabel6.Location = new Point(35, 298);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(108, 22);
            uiLabel6.TabIndex = 4;
            uiLabel6.Text = "Note (optional)";
            // 
            // txtNote
            // 
            txtNote.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNote.Location = new Point(38, 321);
            txtNote.Margin = new Padding(4, 5, 4, 5);
            txtNote.MinimumSize = new Size(1, 16);
            txtNote.Name = "txtNote";
            txtNote.Padding = new Padding(5);
            txtNote.Radius = 12;
            txtNote.RectColor = Color.DimGray;
            txtNote.ShowText = false;
            txtNote.Size = new Size(355, 34);
            txtNote.TabIndex = 6;
            txtNote.TextAlignment = ContentAlignment.MiddleLeft;
            txtNote.Watermark = "e.g. Monthly  top-up";
            // 
            // btnCancel_Click
            // 
            btnCancel_Click.BackColor = Color.Transparent;
            btnCancel_Click.FillColor = Color.White;
            btnCancel_Click.FillHoverColor = Color.WhiteSmoke;
            btnCancel_Click.FillPressColor = Color.WhiteSmoke;
            btnCancel_Click.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel_Click.ForeColor = Color.FromArgb(28, 53, 94);
            btnCancel_Click.ForeHoverColor = Color.FromArgb(28, 53, 94);
            btnCancel_Click.ForePressColor = Color.FromArgb(28, 53, 94);
            btnCancel_Click.Location = new Point(138, 375);
            btnCancel_Click.MinimumSize = new Size(1, 1);
            btnCancel_Click.Name = "btnCancel_Click";
            btnCancel_Click.Radius = 16;
            btnCancel_Click.RectColor = Color.Gainsboro;
            btnCancel_Click.RectHoverColor = Color.Gainsboro;
            btnCancel_Click.RectPressColor = Color.Gainsboro;
            btnCancel_Click.Size = new Size(105, 39);
            btnCancel_Click.TabIndex = 7;
            btnCancel_Click.Text = "Cancel";
            btnCancel_Click.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnCancel_Click.Click += btnCancel_Click_Click;
            // 
            // btnConfirm_Click
            // 
            btnConfirm_Click.BackColor = Color.Transparent;
            btnConfirm_Click.FillColor = Color.FromArgb(28, 53, 94);
            btnConfirm_Click.FillHoverColor = Color.LightSlateGray;
            btnConfirm_Click.FillPressColor = Color.LightSlateGray;
            btnConfirm_Click.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirm_Click.Location = new Point(249, 375);
            btnConfirm_Click.MinimumSize = new Size(1, 1);
            btnConfirm_Click.Name = "btnConfirm_Click";
            btnConfirm_Click.Radius = 16;
            btnConfirm_Click.RectColor = Color.WhiteSmoke;
            btnConfirm_Click.RectHoverColor = Color.WhiteSmoke;
            btnConfirm_Click.RectPressColor = Color.WhiteSmoke;
            btnConfirm_Click.Size = new Size(144, 39);
            btnConfirm_Click.TabIndex = 7;
            btnConfirm_Click.Text = "Confirm Deposit";
            btnConfirm_Click.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnConfirm_Click.Click += uiButton3_Click;
            // 
            // Deposit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(434, 441);
            Controls.Add(btnConfirm_Click);
            Controls.Add(btnCancel_Click);
            Controls.Add(txtNote);
            Controls.Add(txtAmount);
            Controls.Add(cboMethod);
            Controls.Add(cboWallet);
            Controls.Add(uiLabel6);
            Controls.Add(uiLabel5);
            Controls.Add(uiLabel4);
            Controls.Add(uiLabel3);
            Controls.Add(uiPanel1);
            Controls.Add(uiLabel2);
            Controls.Add(uiLabel1);
            Controls.Add(uiButton1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Deposit";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Deposit";
            Load += Deposit_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIComboBox cboWallet;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UITextBox txtAmount;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UIComboBox cboMethod;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UITextBox txtNote;
        private Sunny.UI.UIButton btnCancel_Click;
        private Sunny.UI.UIButton btnConfirm_Click;
    }
}