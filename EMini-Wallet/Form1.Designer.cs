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
            uiPanel1 = new Sunny.UI.UIPanel();
            uiButton1 = new Sunny.UI.UIButton();
            uiMenuButton1 = new Sunny.UI.UIMenuButton();
            uiImageButton1 = new Sunny.UI.UIImageButton();
            uiHeaderButton1 = new Sunny.UI.UIHeaderButton();
            roundedPanel1.SuspendLayout();
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)uiImageButton1).BeginInit();
            SuspendLayout();
            // 
            // uiPanel1
            // 
            uiPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(-2, 1);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Size = new Size(312, 1392);
            uiPanel1.TabIndex = 1;
            uiPanel1.Text = "uiPanel1";
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiPanel2
            // 
            roundedPanel1.BackColor = SystemColors.ButtonHighlight;
            roundedPanel1.BackgroundImage = (Image)resources.GetObject("roundedPanel1.BackgroundImage");
            roundedPanel1.Controls.Add(uiHeaderButton1);
            roundedPanel1.Location = new Point(365, 54);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(258, 128);
            roundedPanel1.TabIndex = 1;
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.Transparent;
            uiPanel1.Controls.Add(uiMenuButton1);
            uiPanel1.FillColor = Color.Black;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.ForeDisableColor = Color.Teal;
            uiPanel1.Location = new Point(309, 170);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 20;
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.RectDisableColor = Color.Transparent;
            uiPanel1.Size = new Size(214, 138);
            uiPanel1.TabIndex = 2;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            uiPanel1.Click += uiPanel1_Click;
            // 
            // uiButton1
            // 
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(443, 277);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Size = new Size(244, 61);
            uiButton1.TabIndex = 3;
            uiButton1.Text = "uiButton1";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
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
            // uiImageButton1
            // 
            uiImageButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiImageButton1.Location = new Point(479, 203);
            uiImageButton1.Name = "uiImageButton1";
            uiImageButton1.Size = new Size(197, 36);
            uiImageButton1.TabIndex = 5;
            uiImageButton1.TabStop = false;
            uiImageButton1.Text = "uiImageButton1";
            // 
            // uiHeaderButton1
            // 
            uiHeaderButton1.FillColor = Color.White;
            uiHeaderButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiHeaderButton1.GroupIndex = 1;
            uiHeaderButton1.Location = new Point(49, 3);
            uiHeaderButton1.MinimumSize = new Size(1, 1);
            uiHeaderButton1.Name = "uiHeaderButton1";
            uiHeaderButton1.Padding = new Padding(0, 8, 0, 3);
            uiHeaderButton1.PageIndex = 1;
            uiHeaderButton1.Radius = 20;
            uiHeaderButton1.RadiusSides = Sunny.UI.UICornerRadiusSides.None;
            uiHeaderButton1.RectSides = ToolStripStatusLabelBorderSides.None;
            uiHeaderButton1.Size = new Size(124, 68);
            uiHeaderButton1.TabIndex = 6;
            uiHeaderButton1.Text = "uiHeaderButton1";
            uiHeaderButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(741, 409);
            Controls.Add(uiImageButton1);
            Controls.Add(uiButton1);
            Controls.Add(uiPanel1);
            Controls.Add(roundedPanel1);
            Controls.Add(label1);
            Margin = new Padding(2);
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
    }
}
