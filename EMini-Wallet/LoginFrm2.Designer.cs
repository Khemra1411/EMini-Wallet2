namespace EMini_Wallet
{
    partial class LoginFrm2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginFrm2));
            panel1 = new Panel();
            uiLabel4 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label7 = new Label();
            label6 = new Label();
            label2 = new Label();
            Email_txt = new Sunny.UI.UIIPTextBox();
            label3 = new Label();
            uiipTextBox1 = new Sunny.UI.UIIPTextBox();
            label4 = new Label();
            uiButton1 = new Sunny.UI.UIButton();
            label5 = new Label();
            CreateOne_link = new Sunny.UI.UILinkLabel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(28, 53, 94);
            panel1.Controls.Add(uiLabel4);
            panel1.Controls.Add(uiLabel3);
            panel1.Controls.Add(uiLabel2);
            panel1.Controls.Add(uiLabel1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1036, 1390);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // uiLabel4
            // 
            uiLabel4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            uiLabel4.ForeColor = Color.White;
            uiLabel4.Location = new Point(173, 715);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(547, 50);
            uiLabel4.TabIndex = 4;
            uiLabel4.Text = "one clean dashboard";
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            uiLabel3.ForeColor = Color.White;
            uiLabel3.Location = new Point(173, 682);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(547, 50);
            uiLabel3.TabIndex = 5;
            uiLabel3.Text = "Deposit, send and track every transaction from ";
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            uiLabel2.ForeColor = Color.White;
            uiLabel2.Location = new Point(173, 610);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(547, 72);
            uiLabel2.TabIndex = 6;
            uiLabel2.Text = "Money management";
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            uiLabel1.ForeColor = Color.White;
            uiLabel1.Location = new Point(173, 543);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(406, 73);
            uiLabel1.TabIndex = 7;
            uiLabel1.Text = "Simple, Secure";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Black", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(202, 161, 45);
            label1.Location = new Point(138, 44);
            label1.Name = "label1";
            label1.Size = new Size(298, 70);
            label1.TabIndex = 3;
            label1.Text = "PayPocket";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(202, 161, 45);
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(57, 42);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(75, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.ButtonHighlight;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Gray;
            label7.Location = new Point(1325, 340);
            label7.Name = "label7";
            label7.Size = new Size(302, 28);
            label7.TabIndex = 5;
            label7.Text = "Log in to your PayPocket account";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ControlLightLight;
            label6.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(1311, 262);
            label6.Name = "label6";
            label6.Size = new Size(411, 74);
            label6.TabIndex = 4;
            label6.Text = "Welcome back";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ButtonHighlight;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(1329, 394);
            label2.Name = "label2";
            label2.Size = new Size(72, 32);
            label2.TabIndex = 5;
            label2.Text = "Email";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Email_txt
            // 
            Email_txt.FillColor2 = Color.FromArgb(235, 243, 255);
            Email_txt.Font = new Font("Microsoft Sans Serif", 12F);
            Email_txt.Location = new Point(1337, 441);
            Email_txt.Margin = new Padding(4, 5, 4, 5);
            Email_txt.MinimumSize = new Size(1, 1);
            Email_txt.Name = "Email_txt";
            Email_txt.Padding = new Padding(1);
            Email_txt.RectColor = Color.FromArgb(109, 109, 103);
            Email_txt.ShowText = false;
            Email_txt.Size = new Size(558, 60);
            Email_txt.TabIndex = 6;
            Email_txt.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ButtonHighlight;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(1334, 531);
            label3.Name = "label3";
            label3.Size = new Size(115, 32);
            label3.TabIndex = 5;
            label3.Text = "Password";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiipTextBox1
            // 
            uiipTextBox1.FillColor2 = Color.FromArgb(235, 243, 255);
            uiipTextBox1.Font = new Font("Microsoft Sans Serif", 12F);
            uiipTextBox1.Location = new Point(1340, 577);
            uiipTextBox1.Margin = new Padding(4, 5, 4, 5);
            uiipTextBox1.MinimumSize = new Size(1, 1);
            uiipTextBox1.Name = "uiipTextBox1";
            uiipTextBox1.Padding = new Padding(1);
            uiipTextBox1.RectColor = Color.FromArgb(109, 109, 103);
            uiipTextBox1.ShowText = false;
            uiipTextBox1.Size = new Size(555, 60);
            uiipTextBox1.TabIndex = 6;
            uiipTextBox1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ButtonHighlight;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DodgerBlue;
            label4.Location = new Point(1682, 531);
            label4.Name = "label4";
            label4.Size = new Size(213, 32);
            label4.TabIndex = 5;
            label4.Text = "Forgot password ?";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiButton1
            // 
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(1341, 688);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 20;
            uiButton1.Size = new Size(554, 78);
            uiButton1.TabIndex = 7;
            uiButton1.Text = "Log in";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ButtonHighlight;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(1431, 790);
            label5.Name = "label5";
            label5.Size = new Size(269, 32);
            label5.TabIndex = 5;
            label5.Text = "Don't have an account?";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CreateOne_link
            // 
            CreateOne_link.ActiveLinkColor = Color.FromArgb(80, 160, 255);
            CreateOne_link.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            CreateOne_link.ForeColor = Color.DodgerBlue;
            CreateOne_link.LinkBehavior = LinkBehavior.AlwaysUnderline;
            CreateOne_link.LinkColor = Color.DodgerBlue;
            CreateOne_link.Location = new Point(1696, 788);
            CreateOne_link.Name = "CreateOne_link";
            CreateOne_link.Size = new Size(150, 34);
            CreateOne_link.TabIndex = 8;
            CreateOne_link.TabStop = true;
            CreateOne_link.Text = "Create one";
            CreateOne_link.VisitedLinkColor = Color.FromArgb(230, 80, 80);
            // 
            // LoginFrm2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(2166, 1384);
            Controls.Add(CreateOne_link);
            Controls.Add(uiButton1);
            Controls.Add(uiipTextBox1);
            Controls.Add(Email_txt);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(panel1);
            ForeColor = Color.DodgerBlue;
            Name = "LoginFrm2";
            ShowIcon = false;
            Text = "Login Form";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Label label7;
        private Label label6;
        private Label label2;
        private Sunny.UI.UIIPTextBox Email_txt;
        private Label label3;
        private Sunny.UI.UIIPTextBox uiipTextBox1;
        private Label label4;
        private Sunny.UI.UIButton uiButton1;
        private Label label5;
        private Sunny.UI.UILinkLabel CreateOne_link;
    }
}