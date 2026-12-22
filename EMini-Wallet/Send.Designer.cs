namespace EMini_Wallet
{
    partial class Send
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Send));
            btnConfirm_Click = new Sunny.UI.UIButton();
            btnCancel_Click = new Sunny.UI.UIButton();
            txtNote = new Sunny.UI.UITextBox();
            txtRecipient = new Sunny.UI.UITextBox();
            cboWallet = new Sunny.UI.UIComboBox();
            uiLabel6 = new Sunny.UI.UILabel();
            uiLabel5 = new Sunny.UI.UILabel();
            uiLabel4 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            uiButton1 = new Sunny.UI.UIButton();
            txtAmount = new Sunny.UI.UITextBox();
            SuspendLayout();
            // 
            // btnConfirm_Click
            // 
            btnConfirm_Click.BackColor = Color.Transparent;
            btnConfirm_Click.FillColor = Color.FromArgb(28, 53, 94);
            btnConfirm_Click.FillHoverColor = Color.LightSlateGray;
            btnConfirm_Click.FillPressColor = Color.LightSlateGray;
            btnConfirm_Click.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirm_Click.Location = new Point(247, 374);
            btnConfirm_Click.MinimumSize = new Size(1, 1);
            btnConfirm_Click.Name = "btnConfirm_Click";
            btnConfirm_Click.Radius = 16;
            btnConfirm_Click.RectColor = Color.WhiteSmoke;
            btnConfirm_Click.RectHoverColor = Color.WhiteSmoke;
            btnConfirm_Click.RectPressColor = Color.WhiteSmoke;
            btnConfirm_Click.Size = new Size(144, 39);
            btnConfirm_Click.TabIndex = 20;
            btnConfirm_Click.Text = "Send money";
            btnConfirm_Click.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnConfirm_Click.Click += btnConfirm_Click_Click;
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
            btnCancel_Click.Location = new Point(136, 374);
            btnCancel_Click.MinimumSize = new Size(1, 1);
            btnCancel_Click.Name = "btnCancel_Click";
            btnCancel_Click.Radius = 16;
            btnCancel_Click.RectColor = Color.Gainsboro;
            btnCancel_Click.RectHoverColor = Color.Gainsboro;
            btnCancel_Click.RectPressColor = Color.Gainsboro;
            btnCancel_Click.Size = new Size(105, 39);
            btnCancel_Click.TabIndex = 21;
            btnCancel_Click.Text = "Cancel";
            btnCancel_Click.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnCancel_Click.Click += btnCancel_Click_Click;
            // 
            // txtNote
            // 
            txtNote.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNote.Location = new Point(36, 320);
            txtNote.Margin = new Padding(4, 5, 4, 5);
            txtNote.MinimumSize = new Size(1, 16);
            txtNote.Name = "txtNote";
            txtNote.Padding = new Padding(5);
            txtNote.Radius = 12;
            txtNote.RectColor = Color.DimGray;
            txtNote.ShowText = false;
            txtNote.Size = new Size(355, 34);
            txtNote.TabIndex = 18;
            txtNote.TextAlignment = ContentAlignment.MiddleLeft;
            txtNote.Watermark = "e.g. Dinner split";
            // 
            // txtRecipient
            // 
            txtRecipient.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRecipient.Location = new Point(36, 193);
            txtRecipient.Margin = new Padding(4, 5, 4, 5);
            txtRecipient.MinimumSize = new Size(1, 16);
            txtRecipient.Name = "txtRecipient";
            txtRecipient.Padding = new Padding(5);
            txtRecipient.Radius = 12;
            txtRecipient.RectColor = Color.DimGray;
            txtRecipient.ShowText = false;
            txtRecipient.Size = new Size(355, 34);
            txtRecipient.TabIndex = 19;
            txtRecipient.TextAlignment = ContentAlignment.MiddleLeft;
            txtRecipient.Watermark = "e.g. komi@paypocket.io";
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
            cboWallet.Location = new Point(36, 127);
            cboWallet.Margin = new Padding(4, 5, 4, 5);
            cboWallet.MinimumSize = new Size(63, 0);
            cboWallet.Name = "cboWallet";
            cboWallet.Padding = new Padding(0, 0, 30, 2);
            cboWallet.Radius = 12;
            cboWallet.RectColor = Color.DimGray;
            cboWallet.RectDisableColor = Color.WhiteSmoke;
            cboWallet.Size = new Size(355, 34);
            cboWallet.SymbolSize = 24;
            cboWallet.TabIndex = 17;
            cboWallet.TextAlignment = ContentAlignment.MiddleLeft;
            cboWallet.Watermark = "Main Wallet (USD)--$150.67";
            cboWallet.WatermarkColor = Color.Black;
            // 
            // uiLabel6
            // 
            uiLabel6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel6.ForeColor = Color.Black;
            uiLabel6.Location = new Point(33, 297);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(108, 22);
            uiLabel6.TabIndex = 12;
            uiLabel6.Text = "Note (optional)";
            // 
            // uiLabel5
            // 
            uiLabel5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel5.ForeColor = Color.Black;
            uiLabel5.Location = new Point(33, 231);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(119, 23);
            uiLabel5.TabIndex = 13;
            uiLabel5.Text = "Amount";
            // 
            // uiLabel4
            // 
            uiLabel4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.Black;
            uiLabel4.Location = new Point(33, 168);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(247, 22);
            uiLabel4.TabIndex = 14;
            uiLabel4.Text = "Recipient (email, username, or note)";
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.Black;
            uiLabel3.Location = new Point(33, 102);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(119, 23);
            uiLabel3.TabIndex = 15;
            uiLabel3.Text = "From wallet";
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.WhiteSmoke;
            uiPanel1.FillColor = Color.WhiteSmoke;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(0, 82);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 1;
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(434, 1);
            uiPanel1.TabIndex = 11;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.DimGray;
            uiLabel2.Location = new Point(33, 57);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(276, 20);
            uiLabel2.TabIndex = 10;
            uiLabel2.Text = "Send money to another person or wallet.";
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(31, 28);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(168, 23);
            uiLabel1.TabIndex = 9;
            uiLabel1.Text = "Send / Transfer";
            // 
            // uiButton1
            // 
            uiButton1.BackColor = Color.Transparent;
            uiButton1.BackgroundImage = (Image)resources.GetObject("uiButton1.BackgroundImage");
            uiButton1.BackgroundImageLayout = ImageLayout.Stretch;
            uiButton1.FillColor = Color.Transparent;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(366, 33);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.RectColor = Color.Transparent;
            uiButton1.RectHoverColor = Color.WhiteSmoke;
            uiButton1.Size = new Size(25, 25);
            uiButton1.TabIndex = 8;
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.Click += uiButton1_Click;
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAmount.Location = new Point(36, 255);
            txtAmount.Margin = new Padding(4, 5, 4, 5);
            txtAmount.MinimumSize = new Size(1, 16);
            txtAmount.Name = "txtAmount";
            txtAmount.Padding = new Padding(5);
            txtAmount.Radius = 12;
            txtAmount.RectColor = Color.DimGray;
            txtAmount.ShowText = false;
            txtAmount.Size = new Size(355, 34);
            txtAmount.TabIndex = 19;
            txtAmount.TextAlignment = ContentAlignment.MiddleLeft;
            txtAmount.Watermark = "0.00";
            // 
            // Send
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(434, 441);
            Controls.Add(btnConfirm_Click);
            Controls.Add(btnCancel_Click);
            Controls.Add(txtNote);
            Controls.Add(txtAmount);
            Controls.Add(txtRecipient);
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
            Name = "Send";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Send";
            Load += Send_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIButton btnConfirm_Click;
        private Sunny.UI.UIButton btnCancel_Click;
        private Sunny.UI.UITextBox txtNote;
        private Sunny.UI.UITextBox txtRecipient;
        private Sunny.UI.UIComboBox cboWallet;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UITextBox txtAmount;
    }
}