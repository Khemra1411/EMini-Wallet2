namespace EMini_Wallet
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            roundedPanel1 = new EMini_Wallet.Customcontrol.RoundedPanel();
            uiHeaderButton1 = new Sunny.UI.UIHeaderButton();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiMenuButton1 = new Sunny.UI.UIMenuButton();
            uiButton1 = new Sunny.UI.UIButton();
            uiImageButton1 = new Sunny.UI.UIImageButton();
            lostBorderPanel1 = new ReaLTaiizor.Controls.LostBorderPanel();
            panel1 = new ReaLTaiizor.Controls.Panel();
            uiButton2 = new Sunny.UI.UIButton();
            roundedPanel1.SuspendLayout();
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)uiImageButton1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(70, 14);
            label1.TabIndex = 6;
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = SystemColors.ButtonHighlight;
            roundedPanel1.BackgroundImage = (Image)resources.GetObject("roundedPanel1.BackgroundImage");
            roundedPanel1.Controls.Add(uiHeaderButton1);
            roundedPanel1.Location = new Point(256, 32);
            roundedPanel1.Margin = new Padding(2);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(181, 77);
            roundedPanel1.TabIndex = 1;
            // 
            // uiHeaderButton1
            // 
            uiHeaderButton1.FillColor = Color.White;
            uiHeaderButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiHeaderButton1.GroupIndex = 1;
            uiHeaderButton1.Location = new Point(34, 2);
            uiHeaderButton1.Margin = new Padding(2);
            uiHeaderButton1.MinimumSize = new Size(1, 1);
            uiHeaderButton1.Name = "uiHeaderButton1";
            uiHeaderButton1.Padding = new Padding(0, 5, 0, 2);
            uiHeaderButton1.PageIndex = 1;
            uiHeaderButton1.Radius = 20;
            uiHeaderButton1.RadiusSides = Sunny.UI.UICornerRadiusSides.None;
            uiHeaderButton1.RectSides = ToolStripStatusLabelBorderSides.None;
            uiHeaderButton1.Size = new Size(87, 41);
            uiHeaderButton1.TabIndex = 6;
            uiHeaderButton1.Text = "uiHeaderButton1";
            uiHeaderButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiPanel1
            // 
            uiPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            uiPanel1.BackColor = Color.Transparent;
            uiPanel1.Controls.Add(uiMenuButton1);
            uiPanel1.FillColor = Color.Black;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.ForeDisableColor = Color.Teal;
            uiPanel1.Location = new Point(216, 102);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 20;
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.RectDisableColor = Color.Transparent;
            uiPanel1.Size = new Size(150, 432);
            uiPanel1.TabIndex = 2;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            uiPanel1.Click += uiPanel1_Click;
            // 
            // uiMenuButton1
            // 
            uiMenuButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiMenuButton1.Location = new Point(105, 75);
            uiMenuButton1.Menu = null;
            uiMenuButton1.MinimumSize = new Size(1, 1);
            uiMenuButton1.Name = "uiMenuButton1";
            uiMenuButton1.Size = new Size(145, 50);
            uiMenuButton1.TabIndex = 4;
            uiMenuButton1.Text = "uiMenuButton1";
            uiMenuButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton1
            // 
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(310, 166);
            uiButton1.Margin = new Padding(2);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Size = new Size(171, 37);
            uiButton1.TabIndex = 3;
            uiButton1.Text = "uiButton1";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiImageButton1
            // 
            uiImageButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiImageButton1.Location = new Point(335, 122);
            uiImageButton1.Margin = new Padding(2);
            uiImageButton1.Name = "uiImageButton1";
            uiImageButton1.Size = new Size(138, 22);
            uiImageButton1.TabIndex = 5;
            uiImageButton1.TabStop = false;
            uiImageButton1.Text = "uiImageButton1";
            // 
            // lostBorderPanel1
            // 
            lostBorderPanel1.BackColor = Color.FromArgb(63, 63, 70);
            lostBorderPanel1.BorderColor = Color.DodgerBlue;
            lostBorderPanel1.Font = new Font("Segoe UI", 12F);
            lostBorderPanel1.ForeColor = Color.White;
            lostBorderPanel1.Location = new Point(42, 102);
            lostBorderPanel1.Name = "lostBorderPanel1";
            lostBorderPanel1.Padding = new Padding(5);
            lostBorderPanel1.ShowText = true;
            lostBorderPanel1.Size = new Size(168, 179);
            lostBorderPanel1.TabIndex = 7;
            lostBorderPanel1.Text = "lostBorderPanel1";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(39, 51, 63);
            panel1.EdgeColor = Color.FromArgb(32, 41, 50);
            panel1.Location = new Point(23, 308);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(187, 117);
            panel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            panel1.TabIndex = 8;
            panel1.Text = "panel1";
            // 
            // uiButton2
            // 
            uiButton2.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton2.Location = new Point(561, 351);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Size = new Size(100, 35);
            uiButton2.TabIndex = 9;
            uiButton2.Text = "uiButton2";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(931, 594);
            Controls.Add(uiButton2);
            Controls.Add(panel1);
            Controls.Add(lostBorderPanel1);
            Controls.Add(uiImageButton1);
            Controls.Add(uiButton1);
            Controls.Add(uiPanel1);
            Controls.Add(roundedPanel1);
            Controls.Add(label1);
            Margin = new Padding(1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            roundedPanel1.ResumeLayout(false);
            uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)uiImageButton1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Customcontrol.RoundedPanel roundedPanel1;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIMenuButton uiMenuButton1;
        private Sunny.UI.UIImageButton uiImageButton1;
        private Sunny.UI.UIHeaderButton uiHeaderButton1;
        private ReaLTaiizor.Controls.LostBorderPanel lostBorderPanel1;
        private ReaLTaiizor.Controls.Panel panel1;
        private Sunny.UI.UIButton uiButton2;
    }
}
