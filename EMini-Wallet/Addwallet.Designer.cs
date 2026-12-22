namespace EMini_Wallet
{
    partial class Addwallet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Addwallet));
            btnConfirm_Click = new Sunny.UI.UIButton();
            btnCancel_Click = new Sunny.UI.UIButton();
            txtInitial = new Sunny.UI.UITextBox();
            txtName = new Sunny.UI.UITextBox();
            uiLabel6 = new Sunny.UI.UILabel();
            uiLabel4 = new Sunny.UI.UILabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            uiButton1 = new Sunny.UI.UIButton();
            uiLabel3 = new Sunny.UI.UILabel();
            cboCurrency = new Sunny.UI.UIComboBox();
            SuspendLayout();
            // 
            // btnConfirm_Click
            // 
            btnConfirm_Click.BackColor = Color.Transparent;
            btnConfirm_Click.FillColor = Color.FromArgb(28, 53, 94);
            btnConfirm_Click.FillHoverColor = Color.LightSlateGray;
            btnConfirm_Click.FillPressColor = Color.LightSlateGray;
            btnConfirm_Click.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirm_Click.Location = new Point(341, 592);
            btnConfirm_Click.Margin = new Padding(4, 5, 4, 5);
            btnConfirm_Click.MinimumSize = new Size(1, 2);
            btnConfirm_Click.Name = "btnConfirm_Click";
            btnConfirm_Click.Radius = 16;
            btnConfirm_Click.RectColor = Color.WhiteSmoke;
            btnConfirm_Click.Size = new Size(206, 65);
            btnConfirm_Click.TabIndex = 34;
            btnConfirm_Click.Text = "Create Wallet";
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
            btnCancel_Click.Location = new Point(183, 592);
            btnCancel_Click.Margin = new Padding(4, 5, 4, 5);
            btnCancel_Click.MinimumSize = new Size(1, 2);
            btnCancel_Click.Name = "btnCancel_Click";
            btnCancel_Click.Radius = 16;
            btnCancel_Click.RectColor = Color.Gainsboro;
            btnCancel_Click.RectHoverColor = Color.Gainsboro;
            btnCancel_Click.RectPressColor = Color.Gainsboro;
            btnCancel_Click.Size = new Size(150, 65);
            btnCancel_Click.TabIndex = 35;
            btnCancel_Click.Text = "Cancel";
            btnCancel_Click.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnCancel_Click.Click += btnCancel_Click_Click;
            // 
            // txtInitial
            // 
            txtInitial.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInitial.Location = new Point(40, 462);
            txtInitial.Margin = new Padding(6, 8, 6, 8);
            txtInitial.MinimumSize = new Size(1, 27);
            txtInitial.Name = "txtInitial";
            txtInitial.Padding = new Padding(7, 8, 7, 8);
            txtInitial.Radius = 12;
            txtInitial.RectColor = Color.DimGray;
            txtInitial.ShowText = false;
            txtInitial.Size = new Size(507, 57);
            txtInitial.TabIndex = 31;
            txtInitial.TextAlignment = ContentAlignment.MiddleLeft;
            txtInitial.Watermark = "0.00";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(40, 205);
            txtName.Margin = new Padding(6, 8, 6, 8);
            txtName.MinimumSize = new Size(1, 27);
            txtName.Name = "txtName";
            txtName.Padding = new Padding(7, 8, 7, 8);
            txtName.Radius = 12;
            txtName.RectColor = Color.DimGray;
            txtName.ShowText = false;
            txtName.Size = new Size(507, 57);
            txtName.TabIndex = 33;
            txtName.TextAlignment = ContentAlignment.MiddleLeft;
            txtName.Watermark = "e.g. Travel , Saving KHR";
            // 
            // uiLabel6
            // 
            uiLabel6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel6.ForeColor = Color.Black;
            uiLabel6.Location = new Point(36, 423);
            uiLabel6.Margin = new Padding(4, 0, 4, 0);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(154, 37);
            uiLabel6.TabIndex = 26;
            uiLabel6.Text = "Initial deposit (optional)";
            // 
            // uiLabel4
            // 
            uiLabel4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.Black;
            uiLabel4.Location = new Point(36, 163);
            uiLabel4.Margin = new Padding(4, 0, 4, 0);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(353, 37);
            uiLabel4.TabIndex = 28;
            uiLabel4.Text = "Wallet name";
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.WhiteSmoke;
            uiPanel1.FillColor = Color.WhiteSmoke;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(-11, 105);
            uiPanel1.Margin = new Padding(6, 8, 6, 8);
            uiPanel1.MinimumSize = new Size(1, 2);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 1;
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(620, 2);
            uiPanel1.TabIndex = 25;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.DimGray;
            uiLabel2.Location = new Point(36, 63);
            uiLabel2.Margin = new Padding(4, 0, 4, 0);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(394, 33);
            uiLabel2.TabIndex = 24;
            uiLabel2.Text = "Create a wallet in another currency.";
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(33, 15);
            uiLabel1.Margin = new Padding(4, 0, 4, 0);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(240, 38);
            uiLabel1.TabIndex = 23;
            uiLabel1.Text = "Add a new wallet";
            // 
            // uiButton1
            // 
            uiButton1.BackColor = Color.Transparent;
            uiButton1.BackgroundImage = (Image)resources.GetObject("uiButton1.BackgroundImage");
            uiButton1.BackgroundImageLayout = ImageLayout.Stretch;
            uiButton1.FillColor = Color.Transparent;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(511, 23);
            uiButton1.Margin = new Padding(4, 5, 4, 5);
            uiButton1.MinimumSize = new Size(1, 2);
            uiButton1.Name = "uiButton1";
            uiButton1.RectColor = Color.Transparent;
            uiButton1.RectHoverColor = Color.WhiteSmoke;
            uiButton1.Size = new Size(36, 42);
            uiButton1.TabIndex = 22;
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.Click += uiButton1_Click;
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.Black;
            uiLabel3.Location = new Point(36, 292);
            uiLabel3.Margin = new Padding(4, 0, 4, 0);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(170, 38);
            uiLabel3.TabIndex = 29;
            uiLabel3.Text = "From wallet";
            // 
            // cboCurrency
            // 
            cboCurrency.DataSource = null;
            cboCurrency.FillColor = Color.White;
            cboCurrency.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCurrency.ForeColor = Color.Black;
            cboCurrency.ItemHoverColor = Color.WhiteSmoke;
            cboCurrency.ItemRectColor = Color.WhiteSmoke;
            cboCurrency.Items.AddRange(new object[] { "USD--US Dollar", "KHR--Cambodia Riel" });
            cboCurrency.ItemSelectBackColor = Color.WhiteSmoke;
            cboCurrency.ItemSelectForeColor = Color.WhiteSmoke;
            cboCurrency.Location = new Point(40, 333);
            cboCurrency.Margin = new Padding(6, 8, 6, 8);
            cboCurrency.MinimumSize = new Size(90, 0);
            cboCurrency.Name = "cboCurrency";
            cboCurrency.Padding = new Padding(0, 0, 43, 3);
            cboCurrency.Radius = 12;
            cboCurrency.RectColor = Color.DimGray;
            cboCurrency.RectDisableColor = Color.WhiteSmoke;
            cboCurrency.Size = new Size(507, 57);
            cboCurrency.SymbolSize = 24;
            cboCurrency.TabIndex = 30;
            cboCurrency.TextAlignment = ContentAlignment.MiddleLeft;
            cboCurrency.Watermark = "USD--US Dollar";
            cboCurrency.WatermarkColor = Color.Black;
            // 
            // Addwallet
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(597, 670);
            Controls.Add(btnConfirm_Click);
            Controls.Add(btnCancel_Click);
            Controls.Add(txtInitial);
            Controls.Add(txtName);
            Controls.Add(cboCurrency);
            Controls.Add(uiLabel6);
            Controls.Add(uiLabel4);
            Controls.Add(uiLabel3);
            Controls.Add(uiPanel1);
            Controls.Add(uiLabel2);
            Controls.Add(uiLabel1);
            Controls.Add(uiButton1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Addwallet";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Addwallet";
            Load += Addwallet_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIButton btnConfirm_Click;
        private Sunny.UI.UIButton btnCancel_Click;
        private Sunny.UI.UITextBox txtInitial;
        private Sunny.UI.UITextBox txtName;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIComboBox cboCurrency;
    }
}