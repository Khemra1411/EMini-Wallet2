namespace EMini_Wallet
{
    partial class LogOutFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogOutFrm));
            CancelBtn = new Sunny.UI.UIButton();
            LogOutBtn = new Sunny.UI.UIButton();
            uiButton1 = new Sunny.UI.UIButton();
            uiLabel1 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            SuspendLayout();
            // 
            // CancelBtn
            // 
            CancelBtn.BackColor = Color.Transparent;
            CancelBtn.FillColor = Color.White;
            CancelBtn.FillHoverColor = Color.WhiteSmoke;
            CancelBtn.FillPressColor = Color.WhiteSmoke;
            CancelBtn.FillSelectedColor = Color.RoyalBlue;
            CancelBtn.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            CancelBtn.ForeColor = Color.FromArgb(28, 53, 94);
            CancelBtn.ForeHoverColor = Color.FromArgb(28, 53, 94);
            CancelBtn.ForePressColor = Color.WhiteSmoke;
            CancelBtn.Location = new Point(281, 156);
            CancelBtn.Margin = new Padding(2);
            CancelBtn.MinimumSize = new Size(1, 1);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Radius = 20;
            CancelBtn.RectColor = Color.WhiteSmoke;
            CancelBtn.RectHoverColor = Color.WhiteSmoke;
            CancelBtn.RectPressColor = Color.WhiteSmoke;
            CancelBtn.RectSelectedColor = Color.RoyalBlue;
            CancelBtn.Size = new Size(87, 36);
            CancelBtn.TabIndex = 24;
            CancelBtn.Text = "Cancel";
            CancelBtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            CancelBtn.Click += CancelBtn_Click;
            // 
            // LogOutBtn
            // 
            LogOutBtn.BackColor = Color.White;
            LogOutBtn.FillColor = Color.FromArgb(28, 53, 94);
            LogOutBtn.FillHoverColor = Color.LightSlateGray;
            LogOutBtn.FillPressColor = Color.LightSlateGray;
            LogOutBtn.FillSelectedColor = Color.RoyalBlue;
            LogOutBtn.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            LogOutBtn.Location = new Point(383, 156);
            LogOutBtn.Margin = new Padding(2);
            LogOutBtn.MinimumSize = new Size(1, 1);
            LogOutBtn.Name = "LogOutBtn";
            LogOutBtn.Radius = 20;
            LogOutBtn.RectColor = Color.FromArgb(28, 53, 94);
            LogOutBtn.RectHoverColor = Color.FromArgb(28, 53, 94);
            LogOutBtn.RectPressColor = Color.FromArgb(28, 53, 94);
            LogOutBtn.RectSelectedColor = Color.RoyalBlue;
            LogOutBtn.Size = new Size(87, 36);
            LogOutBtn.TabIndex = 24;
            LogOutBtn.Text = "Log out";
            LogOutBtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            LogOutBtn.Click += LogOutBtn_Click;
            // 
            // uiButton1
            // 
            uiButton1.BackColor = Color.Transparent;
            uiButton1.BackgroundImage = (Image)resources.GetObject("uiButton1.BackgroundImage");
            uiButton1.BackgroundImageLayout = ImageLayout.Stretch;
            uiButton1.FillColor = Color.Transparent;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(445, 19);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.RectColor = Color.Transparent;
            uiButton1.RectHoverColor = Color.WhiteSmoke;
            uiButton1.Size = new Size(25, 25);
            uiButton1.TabIndex = 25;
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.Click += uiButton1_Click;
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(28, 53, 94);
            uiLabel1.Location = new Point(28, 14);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(337, 33);
            uiLabel1.TabIndex = 26;
            uiLabel1.Text = "Log out of your PayPocket ?";
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.DimGray;
            uiLabel2.Location = new Point(30, 83);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(440, 23);
            uiLabel2.TabIndex = 27;
            uiLabel2.Text = "You can sign back in at any time. For security,this will close";
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.DimGray;
            uiLabel3.Location = new Point(28, 106);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(321, 23);
            uiLabel3.TabIndex = 27;
            uiLabel3.Text = " your active session";
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.WhiteSmoke;
            uiPanel1.FillColor = Color.WhiteSmoke;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(0, 57);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 1;
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(499, 1);
            uiPanel1.TabIndex = 28;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // LogOutFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(499, 214);
            Controls.Add(uiPanel1);
            Controls.Add(uiLabel3);
            Controls.Add(uiLabel2);
            Controls.Add(uiLabel1);
            Controls.Add(uiButton1);
            Controls.Add(CancelBtn);
            Controls.Add(LogOutBtn);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LogOutFrm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += LogOutFrm_Load;
            ResumeLayout(false);
        }

        #endregion
        private Sunny.UI.UIButton CancelBtn;
        private Sunny.UI.UIButton LogOutBtn;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIPanel uiPanel1;
    }
}