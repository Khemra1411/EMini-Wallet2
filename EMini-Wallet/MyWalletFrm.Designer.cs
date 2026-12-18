namespace EMini_Wallet
{
    partial class My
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(My));
            SidePanel = new Sunny.UI.UIPanel();
            logoutbtn = new Sunny.UI.UIButton();
            Cardbtn = new Sunny.UI.UIButton();
            Historybtn = new Sunny.UI.UIButton();
            Mywalletbtn = new Sunny.UI.UIButton();
            dashboardbtn = new Sunny.UI.UIButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            uiPanel1 = new Sunny.UI.UIPanel();
            uiSymbolButton1 = new Sunny.UI.UISymbolButton();
            uiLabel1 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            SidePanel.SuspendLayout();
            uiPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // SidePanel
            // 
            SidePanel.BackColor = SystemColors.ActiveCaption;
            SidePanel.Controls.Add(logoutbtn);
            SidePanel.Controls.Add(Cardbtn);
            SidePanel.Controls.Add(Historybtn);
            SidePanel.Controls.Add(Mywalletbtn);
            SidePanel.Controls.Add(dashboardbtn);
            SidePanel.Controls.Add(label1);
            SidePanel.FillColor = Color.FromArgb(28, 53, 94);
            SidePanel.Font = new Font("Microsoft Sans Serif", 12F);
            SidePanel.Location = new Point(0, 0);
            SidePanel.Margin = new Padding(4, 5, 4, 5);
            SidePanel.MinimumSize = new Size(1, 1);
            SidePanel.Name = "SidePanel";
            SidePanel.RectColor = Color.Transparent;
            SidePanel.Size = new Size(405, 1393);
            SidePanel.TabIndex = 0;
            SidePanel.Text = null;
            SidePanel.TextAlignment = ContentAlignment.MiddleCenter;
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
            logoutbtn.Location = new Point(38, 1028);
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
            label1.Font = new Font("Franklin Gothic Medium", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(202, 161, 45);
            label1.Location = new Point(76, 72);
            label1.Name = "label1";
            label1.Size = new Size(273, 65);
            label1.TabIndex = 0;
            label1.Text = "PayPocket";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ControlLightLight;
            label2.Font = new Font("Franklin Gothic Medium", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(28, 53, 94);
            label2.Location = new Point(461, 59);
            label2.Name = "label2";
            label2.Size = new Size(291, 70);
            label2.TabIndex = 1;
            label2.Text = "My wallets";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlLightLight;
            label3.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(474, 129);
            label3.Name = "label3";
            label3.Size = new Size(449, 30);
            label3.TabIndex = 1;
            label3.Text = "Manager the wallet linked to your account";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(uiLabel2);
            uiPanel1.Controls.Add(uiLabel1);
            uiPanel1.Controls.Add(uiSymbolButton1);
            uiPanel1.FillColor = Color.Transparent;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(485, 213);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 16;
            uiPanel1.RectColor = Color.FromArgb(226, 232, 240);
            uiPanel1.Size = new Size(473, 202);
            uiPanel1.TabIndex = 3;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiSymbolButton1
            // 
            uiSymbolButton1.FillColor = Color.FromArgb(241, 245, 249);
            uiSymbolButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiSymbolButton1.Image = (Image)resources.GetObject("uiSymbolButton1.Image");
            uiSymbolButton1.Location = new Point(24, 24);
            uiSymbolButton1.MinimumSize = new Size(1, 1);
            uiSymbolButton1.Name = "uiSymbolButton1";
            uiSymbolButton1.Size = new Size(57, 52);
            uiSymbolButton1.TabIndex = 0;
            uiSymbolButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(93, 25);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(150, 30);
            uiLabel1.TabIndex = 1;
            uiLabel1.Text = "Main Wallet";
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel2.Location = new Point(96, 54);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(45, 30);
            uiLabel2.TabIndex = 1;
            uiLabel2.Text = "USD";
            // 
            // My
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(2041, 1381);
            Controls.Add(uiPanel1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(SidePanel);
            ForeColor = Color.Gray;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "My";
            Text = "MyWalledForm";
            SidePanel.ResumeLayout(false);
            SidePanel.PerformLayout();
            uiPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Sunny.UI.UIPanel SidePanel;
        private Label label1;
        private Sunny.UI.UIButton dashboardbtn;
        private Sunny.UI.UIButton logoutbtn;
        private Sunny.UI.UIButton Cardbtn;
        private Sunny.UI.UIButton Historybtn;
        private Sunny.UI.UIButton Mywalletbtn;
        private Label label2;
        private Label label3;
        private ContextMenuStrip contextMenuStrip1;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UISymbolButton uiSymbolButton1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
    }
}