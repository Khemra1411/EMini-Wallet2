namespace EMini_Wallet
{
    partial class NewCardFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewCardFrm));
            SidePanel = new Sunny.UI.UIPanel();
            pictureBox2 = new PictureBox();
            logoutbtn = new Sunny.UI.UIButton();
            Cardbtn = new Sunny.UI.UIButton();
            Historybtn = new Sunny.UI.UIButton();
            Mywalletbtn = new Sunny.UI.UIButton();
            dashboardbtn = new Sunny.UI.UIButton();
            label1 = new Label();
            SidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // SidePanel
            // 
            SidePanel.BackColor = SystemColors.ActiveCaption;
            SidePanel.Controls.Add(pictureBox2);
            SidePanel.Controls.Add(logoutbtn);
            SidePanel.Controls.Add(Cardbtn);
            SidePanel.Controls.Add(Historybtn);
            SidePanel.Controls.Add(Mywalletbtn);
            SidePanel.Controls.Add(dashboardbtn);
            SidePanel.Controls.Add(label1);
            SidePanel.FillColor = Color.FromArgb(28, 53, 94);
            SidePanel.Font = new Font("Microsoft Sans Serif", 12F);
            SidePanel.Location = new Point(0, -1);
            SidePanel.Margin = new Padding(4, 5, 4, 5);
            SidePanel.MinimumSize = new Size(1, 1);
            SidePanel.Name = "SidePanel";
            SidePanel.RectColor = Color.Transparent;
            SidePanel.Size = new Size(405, 1393);
            SidePanel.TabIndex = 1;
            SidePanel.Text = null;
            SidePanel.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(38, 62);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(62, 67);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // logoutbtn
            // 
            logoutbtn.AllowDrop = true;
            logoutbtn.BackColor = Color.Transparent;
            logoutbtn.BackgroundImage = (Image)resources.GetObject("logoutbtn.BackgroundImage");
            logoutbtn.BackgroundImageLayout = ImageLayout.Zoom;
            logoutbtn.DialogResult = DialogResult.Yes;
            logoutbtn.FillColor = Color.FromArgb(202, 161, 45);
            logoutbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            logoutbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            logoutbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            logoutbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            logoutbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logoutbtn.ForeColor = Color.FromArgb(28, 53, 94);
            logoutbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            logoutbtn.LightColor = Color.FromArgb(28, 53, 94);
            logoutbtn.Location = new Point(76, 1228);
            logoutbtn.MinimumSize = new Size(1, 1);
            logoutbtn.Name = "logoutbtn";
            logoutbtn.Radius = 30;
            logoutbtn.RectColor = Color.FromArgb(202, 161, 45);
            logoutbtn.RectDisableColor = SystemColors.ActiveCaptionText;
            logoutbtn.RectSides = ToolStripStatusLabelBorderSides.None;
            logoutbtn.Size = new Size(300, 76);
            logoutbtn.TabIndex = 2;
            logoutbtn.Text = "Logout";
            logoutbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            logoutbtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // Cardbtn
            // 
            Cardbtn.AllowDrop = true;
            Cardbtn.BackColor = Color.Transparent;
            Cardbtn.BackgroundImage = (Image)resources.GetObject("Cardbtn.BackgroundImage");
            Cardbtn.BackgroundImageLayout = ImageLayout.Zoom;
            Cardbtn.DialogResult = DialogResult.Yes;
            Cardbtn.FillColor = Color.FromArgb(202, 161, 45);
            Cardbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            Cardbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            Cardbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            Cardbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            Cardbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cardbtn.ForeColor = Color.FromArgb(28, 53, 94);
            Cardbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            Cardbtn.LightColor = Color.FromArgb(28, 53, 94);
            Cardbtn.Location = new Point(38, 549);
            Cardbtn.MinimumSize = new Size(1, 1);
            Cardbtn.Name = "Cardbtn";
            Cardbtn.Radius = 30;
            Cardbtn.RectColor = Color.FromArgb(202, 161, 45);
            Cardbtn.RectDisableColor = SystemColors.ActiveCaptionText;
            Cardbtn.RectSides = ToolStripStatusLabelBorderSides.None;
            Cardbtn.Size = new Size(300, 76);
            Cardbtn.TabIndex = 2;
            Cardbtn.Text = "Card";
            Cardbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            Cardbtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // Historybtn
            // 
            Historybtn.AllowDrop = true;
            Historybtn.BackColor = Color.Transparent;
            Historybtn.BackgroundImage = (Image)resources.GetObject("Historybtn.BackgroundImage");
            Historybtn.BackgroundImageLayout = ImageLayout.Zoom;
            Historybtn.DialogResult = DialogResult.Yes;
            Historybtn.FillColor = Color.FromArgb(202, 161, 45);
            Historybtn.FillColor2 = Color.FromArgb(202, 161, 45);
            Historybtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            Historybtn.FillPressColor = Color.FromArgb(202, 161, 45);
            Historybtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            Historybtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Historybtn.ForeColor = Color.FromArgb(28, 53, 94);
            Historybtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            Historybtn.LightColor = Color.FromArgb(28, 53, 94);
            Historybtn.Location = new Point(38, 444);
            Historybtn.MinimumSize = new Size(1, 1);
            Historybtn.Name = "Historybtn";
            Historybtn.Radius = 30;
            Historybtn.RectColor = Color.FromArgb(202, 161, 45);
            Historybtn.RectDisableColor = SystemColors.ActiveCaptionText;
            Historybtn.RectSides = ToolStripStatusLabelBorderSides.None;
            Historybtn.Size = new Size(300, 76);
            Historybtn.TabIndex = 2;
            Historybtn.Text = "History";
            Historybtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            Historybtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // Mywalletbtn
            // 
            Mywalletbtn.AllowDrop = true;
            Mywalletbtn.BackColor = Color.Transparent;
            Mywalletbtn.BackgroundImage = (Image)resources.GetObject("Mywalletbtn.BackgroundImage");
            Mywalletbtn.BackgroundImageLayout = ImageLayout.Zoom;
            Mywalletbtn.DialogResult = DialogResult.Yes;
            Mywalletbtn.FillColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Mywalletbtn.ForeColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.LightColor = Color.FromArgb(28, 53, 94);
            Mywalletbtn.Location = new Point(38, 339);
            Mywalletbtn.MinimumSize = new Size(1, 1);
            Mywalletbtn.Name = "Mywalletbtn";
            Mywalletbtn.Radius = 30;
            Mywalletbtn.RectColor = Color.FromArgb(202, 161, 45);
            Mywalletbtn.RectDisableColor = SystemColors.ActiveCaptionText;
            Mywalletbtn.RectSides = ToolStripStatusLabelBorderSides.None;
            Mywalletbtn.Size = new Size(300, 76);
            Mywalletbtn.TabIndex = 2;
            Mywalletbtn.Text = "My Wallet";
            Mywalletbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            Mywalletbtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // dashboardbtn
            // 
            dashboardbtn.AllowDrop = true;
            dashboardbtn.BackColor = Color.Transparent;
            dashboardbtn.BackgroundImage = (Image)resources.GetObject("dashboardbtn.BackgroundImage");
            dashboardbtn.BackgroundImageLayout = ImageLayout.Zoom;
            dashboardbtn.DialogResult = DialogResult.Yes;
            dashboardbtn.FillColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.FillColor2 = Color.FromArgb(202, 161, 45);
            dashboardbtn.FillHoverColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.FillPressColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.FillSelectedColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.Font = new Font("Franklin Gothic Medium", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboardbtn.ForeColor = Color.FromArgb(28, 53, 94);
            dashboardbtn.ForeDisableColor = Color.FromArgb(28, 53, 94);
            dashboardbtn.LightColor = Color.FromArgb(28, 53, 94);
            dashboardbtn.Location = new Point(38, 237);
            dashboardbtn.MinimumSize = new Size(1, 1);
            dashboardbtn.Name = "dashboardbtn";
            dashboardbtn.Radius = 30;
            dashboardbtn.RectColor = Color.FromArgb(202, 161, 45);
            dashboardbtn.RectDisableColor = SystemColors.ActiveCaptionText;
            dashboardbtn.RectSides = ToolStripStatusLabelBorderSides.None;
            dashboardbtn.Size = new Size(300, 76);
            dashboardbtn.TabIndex = 2;
            dashboardbtn.Text = "Dashboard";
            dashboardbtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            dashboardbtn.TipsForeColor = Color.FromArgb(28, 53, 94);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(202, 161, 45);
            label1.Location = new Point(96, 56);
            label1.Name = "label1";
            label1.Size = new Size(280, 70);
            label1.TabIndex = 0;
            label1.Text = "PayPocket";
            // 
            // NewCardFrm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2152, 1379);
            Controls.Add(SidePanel);
            Name = "NewCardFrm";
            Text = "CardFrm";
            SidePanel.ResumeLayout(false);
            SidePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel SidePanel;
        private PictureBox pictureBox2;
        private Sunny.UI.UIButton logoutbtn;
        private Sunny.UI.UIButton Cardbtn;
        private Sunny.UI.UIButton Historybtn;
        private Sunny.UI.UIButton Mywalletbtn;
        private Sunny.UI.UIButton dashboardbtn;
        private Label label1;
    }
}