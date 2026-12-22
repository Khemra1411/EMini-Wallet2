namespace EMini_Wallet
{
    partial class Createcard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Createcard));
            btnIssueCard = new Sunny.UI.UIButton();
            Canel_btn = new Sunny.UI.UIButton();
            txtHolderName = new Sunny.UI.UITextBox();
            Wallet_cbo = new Sunny.UI.UIComboBox();
            uiLabel6 = new Sunny.UI.UILabel();
            uiLabel4 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            uiButton1 = new Sunny.UI.UIButton();
            cmbCardType = new Sunny.UI.UIComboBox();
            DailyLimit_cbo = new Sunny.UI.UIComboBox();
            uiLabel5 = new Sunny.UI.UILabel();
            SuspendLayout();
            // 
            // btnIssueCard
            // 
            btnIssueCard.BackColor = Color.Transparent;
            btnIssueCard.FillColor = Color.FromArgb(28, 53, 94);
            btnIssueCard.FillHoverColor = Color.LightSlateGray;
            btnIssueCard.FillPressColor = Color.LightSlateGray;
            btnIssueCard.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIssueCard.Location = new Point(239, 338);
            btnIssueCard.MinimumSize = new Size(1, 1);
            btnIssueCard.Name = "btnIssueCard";
            btnIssueCard.Radius = 16;
            btnIssueCard.RectColor = Color.WhiteSmoke;
            btnIssueCard.RectHoverColor = Color.WhiteSmoke;
            btnIssueCard.RectPressColor = Color.WhiteSmoke;
            btnIssueCard.Size = new Size(144, 39);
            btnIssueCard.TabIndex = 46;
            btnIssueCard.Text = "Issue card";
            btnIssueCard.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnIssueCard.Click += btnIssueCard_Click_1;
            // 
            // Canel_btn
            // 
            Canel_btn.BackColor = Color.Transparent;
            Canel_btn.FillColor = Color.White;
            Canel_btn.FillHoverColor = Color.WhiteSmoke;
            Canel_btn.FillPressColor = Color.WhiteSmoke;
            Canel_btn.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Canel_btn.ForeColor = Color.FromArgb(28, 53, 94);
            Canel_btn.ForeHoverColor = Color.FromArgb(28, 53, 94);
            Canel_btn.Location = new Point(128, 338);
            Canel_btn.MinimumSize = new Size(1, 1);
            Canel_btn.Name = "Canel_btn";
            Canel_btn.Radius = 16;
            Canel_btn.RectColor = Color.Gainsboro;
            Canel_btn.RectDisableColor = Color.Gainsboro;
            Canel_btn.RectHoverColor = Color.Gainsboro;
            Canel_btn.RectPressColor = Color.Gainsboro;
            Canel_btn.Size = new Size(105, 39);
            Canel_btn.TabIndex = 47;
            Canel_btn.Text = "Cancel";
            Canel_btn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // txtHolderName
            // 
            txtHolderName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHolderName.Location = new Point(28, 123);
            txtHolderName.Margin = new Padding(4, 5, 4, 5);
            txtHolderName.MinimumSize = new Size(1, 16);
            txtHolderName.Name = "txtHolderName";
            txtHolderName.Padding = new Padding(5);
            txtHolderName.Radius = 12;
            txtHolderName.RectColor = Color.DimGray;
            txtHolderName.ShowText = false;
            txtHolderName.Size = new Size(355, 34);
            txtHolderName.TabIndex = 45;
            txtHolderName.TextAlignment = ContentAlignment.MiddleLeft;
            txtHolderName.Watermark = "e.g. Online Subsciptions";
            // 
            // Wallet_cbo
            // 
            Wallet_cbo.DataSource = null;
            Wallet_cbo.FillColor = Color.White;
            Wallet_cbo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Wallet_cbo.ForeColor = Color.Black;
            Wallet_cbo.ItemHoverColor = Color.WhiteSmoke;
            Wallet_cbo.ItemRectColor = Color.WhiteSmoke;
            Wallet_cbo.Items.AddRange(new object[] { "Main Wallet (USD)" });
            Wallet_cbo.ItemSelectBackColor = Color.WhiteSmoke;
            Wallet_cbo.ItemSelectForeColor = Color.WhiteSmoke;
            Wallet_cbo.Location = new Point(28, 200);
            Wallet_cbo.Margin = new Padding(4, 5, 4, 5);
            Wallet_cbo.MinimumSize = new Size(63, 0);
            Wallet_cbo.Name = "Wallet_cbo";
            Wallet_cbo.Padding = new Padding(0, 0, 30, 2);
            Wallet_cbo.Radius = 12;
            Wallet_cbo.RectColor = Color.DimGray;
            Wallet_cbo.RectDisableColor = Color.WhiteSmoke;
            Wallet_cbo.Size = new Size(355, 34);
            Wallet_cbo.SymbolSize = 24;
            Wallet_cbo.TabIndex = 43;
            Wallet_cbo.TextAlignment = ContentAlignment.MiddleLeft;
            Wallet_cbo.Watermark = "Main Wallet (USD)";
            Wallet_cbo.WatermarkColor = Color.Black;
            // 
            // uiLabel6
            // 
            uiLabel6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel6.ForeColor = Color.Black;
            uiLabel6.Location = new Point(25, 254);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(108, 22);
            uiLabel6.TabIndex = 40;
            uiLabel6.Text = "Card type";
            // 
            // uiLabel4
            // 
            uiLabel4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.Black;
            uiLabel4.Location = new Point(25, 98);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(247, 22);
            uiLabel4.TabIndex = 41;
            uiLabel4.Text = "Card label";
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.Black;
            uiLabel3.Location = new Point(25, 175);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(119, 23);
            uiLabel3.TabIndex = 42;
            uiLabel3.Text = "Link wallet";
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.WhiteSmoke;
            uiPanel1.FillColor = Color.WhiteSmoke;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(-8, 63);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 1;
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(434, 1);
            uiPanel1.TabIndex = 39;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.DimGray;
            uiLabel2.Location = new Point(25, 38);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(327, 20);
            uiLabel2.TabIndex = 38;
            uiLabel2.Text = "Issue a virtual or physical card linked to a wallet";
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(23, 9);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(168, 23);
            uiLabel1.TabIndex = 37;
            uiLabel1.Text = "Create new card";
            // 
            // uiButton1
            // 
            uiButton1.BackColor = Color.Transparent;
            uiButton1.BackgroundImage = (Image)resources.GetObject("uiButton1.BackgroundImage");
            uiButton1.BackgroundImageLayout = ImageLayout.Stretch;
            uiButton1.FillColor = Color.Transparent;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(358, 14);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.RectColor = Color.Transparent;
            uiButton1.RectHoverColor = Color.WhiteSmoke;
            uiButton1.Size = new Size(25, 25);
            uiButton1.TabIndex = 36;
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.Click += uiButton1_Click;
            // 
            // cmbCardType
            // 
            cmbCardType.DataSource = null;
            cmbCardType.FillColor = Color.White;
            cmbCardType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCardType.ForeColor = Color.Black;
            cmbCardType.ItemHoverColor = Color.WhiteSmoke;
            cmbCardType.ItemRectColor = Color.WhiteSmoke;
            cmbCardType.Items.AddRange(new object[] { "VIRTUAL", "PHYSICAL" });
            cmbCardType.ItemSelectBackColor = Color.WhiteSmoke;
            cmbCardType.ItemSelectForeColor = Color.WhiteSmoke;
            cmbCardType.Location = new Point(28, 281);
            cmbCardType.Margin = new Padding(4, 5, 4, 5);
            cmbCardType.MinimumSize = new Size(63, 0);
            cmbCardType.Name = "cmbCardType";
            cmbCardType.Padding = new Padding(0, 0, 30, 2);
            cmbCardType.Radius = 12;
            cmbCardType.RectColor = Color.DimGray;
            cmbCardType.RectDisableColor = Color.WhiteSmoke;
            cmbCardType.Size = new Size(168, 34);
            cmbCardType.SymbolSize = 24;
            cmbCardType.TabIndex = 44;
            cmbCardType.TextAlignment = ContentAlignment.MiddleLeft;
            cmbCardType.Watermark = "Virtual";
            cmbCardType.WatermarkColor = Color.Black;
            // 
            // DailyLimit_cbo
            // 
            DailyLimit_cbo.DataSource = null;
            DailyLimit_cbo.FillColor = Color.White;
            DailyLimit_cbo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DailyLimit_cbo.ForeColor = Color.Black;
            DailyLimit_cbo.ItemHoverColor = Color.WhiteSmoke;
            DailyLimit_cbo.ItemRectColor = Color.WhiteSmoke;
            DailyLimit_cbo.Items.AddRange(new object[] { "10$", "20$", "50$", "100$" });
            DailyLimit_cbo.ItemSelectBackColor = Color.WhiteSmoke;
            DailyLimit_cbo.ItemSelectForeColor = Color.WhiteSmoke;
            DailyLimit_cbo.Location = new Point(204, 281);
            DailyLimit_cbo.Margin = new Padding(4, 5, 4, 5);
            DailyLimit_cbo.MinimumSize = new Size(63, 0);
            DailyLimit_cbo.Name = "DailyLimit_cbo";
            DailyLimit_cbo.Padding = new Padding(0, 0, 30, 2);
            DailyLimit_cbo.Radius = 12;
            DailyLimit_cbo.RectColor = Color.DimGray;
            DailyLimit_cbo.RectDisableColor = Color.WhiteSmoke;
            DailyLimit_cbo.Size = new Size(179, 34);
            DailyLimit_cbo.SymbolSize = 24;
            DailyLimit_cbo.TabIndex = 44;
            DailyLimit_cbo.TextAlignment = ContentAlignment.MiddleLeft;
            DailyLimit_cbo.Watermark = "0$";
            DailyLimit_cbo.WatermarkColor = Color.Black;
            // 
            // uiLabel5
            // 
            uiLabel5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel5.ForeColor = Color.Black;
            uiLabel5.Location = new Point(204, 254);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(108, 22);
            uiLabel5.TabIndex = 40;
            uiLabel5.Text = "Daily limits ($)";
            // 
            // Createcard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(418, 402);
            Controls.Add(DailyLimit_cbo);
            Controls.Add(cmbCardType);
            Controls.Add(btnIssueCard);
            Controls.Add(Canel_btn);
            Controls.Add(txtHolderName);
            Controls.Add(Wallet_cbo);
            Controls.Add(uiLabel5);
            Controls.Add(uiLabel6);
            Controls.Add(uiLabel4);
            Controls.Add(uiLabel3);
            Controls.Add(uiPanel1);
            Controls.Add(uiLabel2);
            Controls.Add(uiLabel1);
            Controls.Add(uiButton1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Createcard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Createcard";
            Load += Createcard_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIButton btnIssueCard;
        private Sunny.UI.UIButton Canel_btn;
        private Sunny.UI.UITextBox txtHolderName;
        private Sunny.UI.UIComboBox Wallet_cbo;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIComboBox cmbCardType;
        private Sunny.UI.UIComboBox DailyLimit_cbo;
        private Sunny.UI.UILabel uiLabel5;


    }
}
