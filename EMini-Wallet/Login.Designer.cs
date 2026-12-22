namespace EMini_Wallet
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            uiPanel4 = new Sunny.UI.UIPanel();
            uiButton1 = new Sunny.UI.UIButton();
            Lbtnsignup = new Sunny.UI.UIButton();
            Lbtnlogin = new Sunny.UI.UIButton();
            uiLabel10 = new Sunny.UI.UILabel();
            ltxtname = new Sunny.UI.UITextBox();
            uiLabel9 = new Sunny.UI.UILabel();
            uiLabel11 = new Sunny.UI.UILabel();
            uiLabel8 = new Sunny.UI.UILabel();
            uiLabel7 = new Sunny.UI.UILabel();
            ltxtpin = new Sunny.UI.UITextBox();
            btnTogglePin_Click = new Sunny.UI.UISymbolButton();
            uiPanel1 = new Sunny.UI.UIPanel();
            roundedPictureBox1 = new EMini_Wallet.Customcontrol.RoundedPictureBox();
            uiLabel1 = new Sunny.UI.UILabel();
            uiLabel6 = new Sunny.UI.UILabel();
            uiLabel5 = new Sunny.UI.UILabel();
            uiLabel4 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            panel1 = new Panel();
            uiPanel4.SuspendLayout();
            ltxtpin.SuspendLayout();
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // uiPanel4
            // 
            uiPanel4.BackColor = Color.Transparent;
            uiPanel4.Controls.Add(uiButton1);
            uiPanel4.Controls.Add(Lbtnsignup);
            uiPanel4.Controls.Add(Lbtnlogin);
            uiPanel4.Controls.Add(uiLabel10);
            uiPanel4.Controls.Add(ltxtname);
            uiPanel4.Controls.Add(uiLabel9);
            uiPanel4.Controls.Add(uiLabel11);
            uiPanel4.Controls.Add(uiLabel8);
            uiPanel4.Controls.Add(uiLabel7);
            uiPanel4.Controls.Add(ltxtpin);
            uiPanel4.FillColor = Color.White;
            uiPanel4.FillDisableColor = Color.Transparent;
            uiPanel4.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel4.Location = new Point(405, 0);
            uiPanel4.Margin = new Padding(4, 5, 4, 5);
            uiPanel4.MinimumSize = new Size(1, 1);
            uiPanel4.Name = "uiPanel4";
            uiPanel4.Radius = 20;
            uiPanel4.RectColor = Color.Transparent;
            uiPanel4.RectDisableColor = Color.Transparent;
            uiPanel4.Size = new Size(396, 454);
            uiPanel4.TabIndex = 3;
            uiPanel4.Text = null;
            uiPanel4.TextAlignment = ContentAlignment.MiddleCenter;
            uiPanel4.Click += uiPanel4_Click;
            // 
            // uiButton1
            // 
            uiButton1.BackColor = Color.Transparent;
            uiButton1.BackgroundImage = (Image)resources.GetObject("uiButton1.BackgroundImage");
            uiButton1.BackgroundImageLayout = ImageLayout.Stretch;
            uiButton1.FillColor = Color.Transparent;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(344, 16);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.RectColor = Color.Transparent;
            uiButton1.RectHoverColor = Color.WhiteSmoke;
            uiButton1.RectPressColor = Color.WhiteSmoke;
            uiButton1.Size = new Size(25, 25);
            uiButton1.TabIndex = 30;
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.Click += uiButton1_Click;
            // 
            // Lbtnsignup
            // 
            Lbtnsignup.FillColor = Color.Transparent;
            Lbtnsignup.FillDisableColor = Color.Transparent;
            Lbtnsignup.FillHoverColor = Color.Transparent;
            Lbtnsignup.FillPressColor = Color.Transparent;
            Lbtnsignup.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbtnsignup.ForeColor = Color.FromArgb(28, 53, 94);
            Lbtnsignup.ForeHoverColor = Color.LightSlateGray;
            Lbtnsignup.ForePressColor = Color.LightSlateGray;
            Lbtnsignup.Location = new Point(215, 395);
            Lbtnsignup.MinimumSize = new Size(1, 1);
            Lbtnsignup.Name = "Lbtnsignup";
            Lbtnsignup.RectColor = Color.White;
            Lbtnsignup.RectHoverColor = Color.White;
            Lbtnsignup.RectPressColor = Color.White;
            Lbtnsignup.Size = new Size(83, 16);
            Lbtnsignup.TabIndex = 4;
            Lbtnsignup.Text = "Create one";
            Lbtnsignup.TipsFont = new Font("Microsoft Sans Serif", 9F);
            Lbtnsignup.TipsForeColor = Color.MediumBlue;
            Lbtnsignup.Click += Lbtnsignup_Click;
            // 
            // Lbtnlogin
            // 
            Lbtnlogin.FillColor = Color.FromArgb(28, 53, 94);
            Lbtnlogin.FillHoverColor = Color.LightSlateGray;
            Lbtnlogin.FillPressColor = Color.LightSlateGray;
            Lbtnlogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbtnlogin.Location = new Point(70, 346);
            Lbtnlogin.MinimumSize = new Size(1, 1);
            Lbtnlogin.Name = "Lbtnlogin";
            Lbtnlogin.Radius = 15;
            Lbtnlogin.RectColor = Color.WhiteSmoke;
            Lbtnlogin.RectHoverColor = Color.WhiteSmoke;
            Lbtnlogin.RectPressColor = Color.WhiteSmoke;
            Lbtnlogin.Size = new Size(298, 42);
            Lbtnlogin.TabIndex = 5;
            Lbtnlogin.Text = "Log in";
            Lbtnlogin.TipsFont = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            // 
            // uiLabel10
            // 
            uiLabel10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel10.ForeColor = Color.DimGray;
            uiLabel10.Location = new Point(70, 258);
            uiLabel10.Name = "uiLabel10";
            uiLabel10.Size = new Size(51, 19);
            uiLabel10.TabIndex = 2;
            uiLabel10.Text = "Pin";
            // 
            // ltxtname
            // 
            ltxtname.FillColor = Color.WhiteSmoke;
            ltxtname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ltxtname.Location = new Point(70, 204);
            ltxtname.Margin = new Padding(4, 5, 4, 5);
            ltxtname.MinimumSize = new Size(1, 16);
            ltxtname.Name = "ltxtname";
            ltxtname.Padding = new Padding(5);
            ltxtname.Radius = 15;
            ltxtname.RectColor = Color.WhiteSmoke;
            ltxtname.ShowText = false;
            ltxtname.Size = new Size(299, 35);
            ltxtname.TabIndex = 3;
            ltxtname.TextAlignment = ContentAlignment.MiddleLeft;
            ltxtname.Watermark = "Name or Phone number";
            // 
            // uiLabel9
            // 
            uiLabel9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel9.ForeColor = Color.DimGray;
            uiLabel9.Location = new Point(70, 180);
            uiLabel9.Name = "uiLabel9";
            uiLabel9.Size = new Size(181, 19);
            uiLabel9.TabIndex = 2;
            uiLabel9.Text = "Name or Phnoe number";
            uiLabel9.Click += uiLabel9_Click;
            // 
            // uiLabel11
            // 
            uiLabel11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel11.ForeColor = Color.DimGray;
            uiLabel11.Location = new Point(70, 395);
            uiLabel11.Name = "uiLabel11";
            uiLabel11.Size = new Size(155, 19);
            uiLabel11.TabIndex = 1;
            uiLabel11.Text = "Don't have an account?";
            // 
            // uiLabel8
            // 
            uiLabel8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel8.ForeColor = Color.DimGray;
            uiLabel8.Location = new Point(70, 136);
            uiLabel8.Name = "uiLabel8";
            uiLabel8.Size = new Size(255, 19);
            uiLabel8.TabIndex = 1;
            uiLabel8.Text = "Log in to your PayPocket account";
            // 
            // uiLabel7
            // 
            uiLabel7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel7.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel7.Location = new Point(70, 98);
            uiLabel7.Name = "uiLabel7";
            uiLabel7.Size = new Size(181, 38);
            uiLabel7.TabIndex = 0;
            uiLabel7.Text = "Welcome back";
            // 
            // ltxtpin
            // 
            ltxtpin.Controls.Add(btnTogglePin_Click);
            ltxtpin.FillColor = Color.WhiteSmoke;
            ltxtpin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ltxtpin.ImeMode = ImeMode.Disable;
            ltxtpin.Location = new Point(70, 282);
            ltxtpin.Margin = new Padding(4, 5, 4, 5);
            ltxtpin.MinimumSize = new Size(1, 16);
            ltxtpin.Name = "ltxtpin";
            ltxtpin.Padding = new Padding(5);
            ltxtpin.PasswordChar = '*';
            ltxtpin.Radius = 15;
            ltxtpin.RectColor = Color.WhiteSmoke;
            ltxtpin.ShowText = false;
            ltxtpin.Size = new Size(299, 35);
            ltxtpin.TabIndex = 3;
            ltxtpin.TextAlignment = ContentAlignment.MiddleLeft;
            ltxtpin.Watermark = "Enter your pin";
            ltxtpin.TextChanged += ltxtpin_TextChanged;
            // 
            // btnTogglePin_Click
            // 
            btnTogglePin_Click.Anchor = AnchorStyles.Right;
            btnTogglePin_Click.BackColor = Color.Transparent;
            btnTogglePin_Click.Cursor = Cursors.Hand;
            btnTogglePin_Click.FillColor = Color.WhiteSmoke;
            btnTogglePin_Click.FillColor2 = Color.FromArgb(110, 190, 40);
            btnTogglePin_Click.FillHoverColor = Color.WhiteSmoke;
            btnTogglePin_Click.FillPressColor = Color.WhiteSmoke;
            btnTogglePin_Click.FillSelectedColor = Color.FromArgb(88, 152, 32);
            btnTogglePin_Click.Font = new Font("Microsoft Sans Serif", 12F);
            btnTogglePin_Click.LightColor = Color.FromArgb(245, 251, 241);
            btnTogglePin_Click.Location = new Point(272, 8);
            btnTogglePin_Click.MinimumSize = new Size(1, 1);
            btnTogglePin_Click.Name = "btnTogglePin_Click";
            btnTogglePin_Click.RectColor = Color.WhiteSmoke;
            btnTogglePin_Click.RectHoverColor = Color.WhiteSmoke;
            btnTogglePin_Click.RectPressColor = Color.WhiteSmoke;
            btnTogglePin_Click.RectSelectedColor = Color.FromArgb(88, 152, 32);
            btnTogglePin_Click.Size = new Size(19, 19);
            btnTogglePin_Click.Style = Sunny.UI.UIStyle.Custom;
            btnTogglePin_Click.Symbol = 61550;
            btnTogglePin_Click.SymbolColor = Color.DimGray;
            btnTogglePin_Click.SymbolHoverColor = Color.DimGray;
            btnTogglePin_Click.SymbolPressColor = Color.DimGray;
            btnTogglePin_Click.TabIndex = 3;
            btnTogglePin_Click.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnTogglePin_Click.Click += uiSymbolButton1_Click;
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(roundedPictureBox1);
            uiPanel1.Controls.Add(uiLabel1);
            uiPanel1.Controls.Add(uiLabel6);
            uiPanel1.Controls.Add(uiLabel5);
            uiPanel1.Controls.Add(uiLabel4);
            uiPanel1.Controls.Add(uiLabel3);
            uiPanel1.Controls.Add(uiLabel2);
            uiPanel1.FillColor = Color.FromArgb(28, 53, 94);
            uiPanel1.FillColor2 = Color.Transparent;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(-2, -2);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(404, 456);
            uiPanel1.TabIndex = 2;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // roundedPictureBox1
            // 
            roundedPictureBox1.BackColor = Color.FromArgb(28, 53, 94);
            roundedPictureBox1.CornerRadius = 8;
            roundedPictureBox1.Image = (Image)resources.GetObject("roundedPictureBox1.Image");
            roundedPictureBox1.Location = new Point(35, 28);
            roundedPictureBox1.Name = "roundedPictureBox1";
            roundedPictureBox1.Size = new Size(46, 46);
            roundedPictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            roundedPictureBox1.TabIndex = 29;
            roundedPictureBox1.TabStop = false;
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.Gold;
            uiLabel1.ImageAlign = ContentAlignment.MiddleLeft;
            uiLabel1.Location = new Point(87, 40);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(100, 23);
            uiLabel1.TabIndex = 28;
            uiLabel1.Text = "PayPocket";
            // 
            // uiLabel6
            // 
            uiLabel6.BackColor = Color.Transparent;
            uiLabel6.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel6.ForeColor = Color.White;
            uiLabel6.Location = new Point(35, 424);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(170, 23);
            uiLabel6.TabIndex = 4;
            uiLabel6.Text = "@ 2026 PayPocket";
            // 
            // uiLabel5
            // 
            uiLabel5.BackColor = Color.Transparent;
            uiLabel5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel5.ForeColor = Color.White;
            uiLabel5.Location = new Point(35, 294);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(170, 23);
            uiLabel5.TabIndex = 4;
            uiLabel5.Text = "one clean dashboard.";
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.Transparent;
            uiLabel4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.White;
            uiLabel4.Location = new Point(35, 271);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(366, 23);
            uiLabel4.TabIndex = 4;
            uiLabel4.Text = "Deposit, send and track every transaction from";
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.White;
            uiLabel3.Location = new Point(35, 220);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(313, 40);
            uiLabel3.TabIndex = 3;
            uiLabel3.Text = "money management";
            // 
            // uiLabel2
            // 
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.White;
            uiLabel2.Location = new Point(35, 180);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(204, 40);
            uiLabel2.TabIndex = 3;
            uiLabel2.Text = "Simple, secure";
            // 
            // panel1
            // 
            panel1.Controls.Add(uiPanel1);
            panel1.Controls.Add(uiPanel4);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(805, 454);
            panel1.TabIndex = 0;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += Login_Load;
            uiPanel4.ResumeLayout(false);
            ltxtpin.ResumeLayout(false);
            uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)roundedPictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel uiPanel4;
        private Sunny.UI.UIButton Lbtnsignup;
        private Sunny.UI.UIButton Lbtnlogin;
        private Sunny.UI.UITextBox ltxtpin;
        private Sunny.UI.UILabel uiLabel10;
        private Sunny.UI.UITextBox ltxtname;
        private Sunny.UI.UILabel uiLabel9;
        private Sunny.UI.UILabel uiLabel11;
        private Sunny.UI.UILabel uiLabel8;
        private Sunny.UI.UILabel uiLabel7;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel2;
        private Panel panel1;
        private Sunny.UI.UISymbolButton btnTogglePin_Click;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton uiButton1;
        private Customcontrol.RoundedPictureBox roundedPictureBox1;
    }
}