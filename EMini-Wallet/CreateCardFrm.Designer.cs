namespace EMini_Wallet
{
    partial class CreateCardFrm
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
            label2 = new Label();
            bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            label1 = new Label();
            CardLabel_txt = new Sunny.UI.UITextBox();
            jkld = new Label();
            LinkedWallet_cbo = new Sunny.UI.UIComboBox();
            roundedPanel1 = new EMini_Wallet.Customcontrol.RoundedPanel();
            CancelBtn = new Sunny.UI.UIButton();
            IssueCardBtn = new Sunny.UI.UIButton();
            uiTextBox1 = new Sunny.UI.UITextBox();
            uiComboBox1 = new Sunny.UI.UIComboBox();
            label4 = new Label();
            label3 = new Label();
            roundedPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(124, 135, 150);
            label2.Location = new Point(43, 57);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(315, 20);
            label2.TabIndex = 3;
            label2.Text = "Issue a virtual or physical card linked to wallet.";
            label2.Click += label2_Click;
            // 
            // bigLabel1
            // 
            bigLabel1.AutoSize = true;
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            bigLabel1.ForeColor = Color.FromArgb(28, 53, 94);
            bigLabel1.Location = new Point(38, 21);
            bigLabel1.Margin = new Padding(2, 0, 2, 0);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(239, 41);
            bigLabel1.TabIndex = 2;
            bigLabel1.Text = "Create new card";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(50, 97);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 3;
            label1.Text = "Card label";
            label1.Click += label2_Click;
            // 
            // CardLabel_txt
            // 
            CardLabel_txt.Font = new Font("Microsoft Sans Serif", 12F);
            CardLabel_txt.ForeColor = Color.Gray;
            CardLabel_txt.Location = new Point(49, 126);
            CardLabel_txt.MinimumSize = new Size(1, 10);
            CardLabel_txt.Name = "CardLabel_txt";
            CardLabel_txt.Padding = new Padding(4, 3, 4, 3);
            CardLabel_txt.Radius = 20;
            CardLabel_txt.RectColor = Color.Gray;
            CardLabel_txt.ShowText = false;
            CardLabel_txt.Size = new Size(427, 37);
            CardLabel_txt.TabIndex = 4;
            CardLabel_txt.Text = "   e.g. Online Subscriptions";
            CardLabel_txt.TextAlignment = ContentAlignment.MiddleLeft;
            CardLabel_txt.Watermark = "";
            // 
            // jkld
            // 
            jkld.AutoSize = true;
            jkld.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            jkld.ForeColor = Color.DimGray;
            jkld.Location = new Point(50, 177);
            jkld.Margin = new Padding(2, 0, 2, 0);
            jkld.Name = "jkld";
            jkld.Size = new Size(96, 20);
            jkld.TabIndex = 3;
            jkld.Text = "Linked wallet";
            jkld.Click += label2_Click;
            // 
            // LinkedWallet_cbo
            // 
            LinkedWallet_cbo.DataSource = null;
            LinkedWallet_cbo.DropDownAutoWidth = true;
            LinkedWallet_cbo.FillColor = Color.White;
            LinkedWallet_cbo.Font = new Font("Microsoft Sans Serif", 12F);
            LinkedWallet_cbo.ForeColor = Color.FromArgb(28, 53, 94);
            LinkedWallet_cbo.ItemHoverColor = Color.FromArgb(155, 200, 255);
            LinkedWallet_cbo.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            LinkedWallet_cbo.Location = new Point(51, 207);
            LinkedWallet_cbo.MinimumSize = new Size(44, 0);
            LinkedWallet_cbo.Name = "LinkedWallet_cbo";
            LinkedWallet_cbo.Padding = new Padding(0, 0, 30, 2);
            LinkedWallet_cbo.Radius = 20;
            LinkedWallet_cbo.RectColor = Color.Gray;
            LinkedWallet_cbo.Size = new Size(427, 37);
            LinkedWallet_cbo.SymbolSize = 24;
            LinkedWallet_cbo.TabIndex = 5;
            LinkedWallet_cbo.Text = "     Main Wallet (USD)\n";
            LinkedWallet_cbo.TextAlignment = ContentAlignment.MiddleLeft;
            LinkedWallet_cbo.Watermark = "";
            LinkedWallet_cbo.SelectedIndexChanged += LinkedWallet_cbo_SelectedIndexChanged_1;
            // 
            // roundedPanel1
            // 
            roundedPanel1.Controls.Add(CancelBtn);
            roundedPanel1.Controls.Add(IssueCardBtn);
            roundedPanel1.Controls.Add(uiTextBox1);
            roundedPanel1.Controls.Add(uiComboBox1);
            roundedPanel1.Controls.Add(bigLabel1);
            roundedPanel1.Controls.Add(LinkedWallet_cbo);
            roundedPanel1.Controls.Add(label2);
            roundedPanel1.Controls.Add(CardLabel_txt);
            roundedPanel1.Controls.Add(label1);
            roundedPanel1.Controls.Add(label4);
            roundedPanel1.Controls.Add(label3);
            roundedPanel1.Controls.Add(jkld);
            roundedPanel1.Location = new Point(4, 0);
            roundedPanel1.Margin = new Padding(2, 2, 2, 2);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(481, 406);
            roundedPanel1.TabIndex = 6;
            // 
            // CancelBtn
            // 
            CancelBtn.BackColor = Color.Transparent;
            CancelBtn.FillColor = SystemColors.Control;
            CancelBtn.FillHoverColor = Color.RoyalBlue;
            CancelBtn.FillPressColor = Color.RoyalBlue;
            CancelBtn.FillSelectedColor = Color.RoyalBlue;
            CancelBtn.Font = new Font("Microsoft Sans Serif", 12F);
            CancelBtn.ForeColor = Color.FromArgb(28, 53, 94);
            CancelBtn.ForePressColor = Color.WhiteSmoke;
            CancelBtn.Location = new Point(228, 358);
            CancelBtn.Margin = new Padding(2, 2, 2, 2);
            CancelBtn.MinimumSize = new Size(1, 1);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Radius = 20;
            CancelBtn.RectColor = Color.Gray;
            CancelBtn.RectHoverColor = Color.RoyalBlue;
            CancelBtn.RectPressColor = Color.RoyalBlue;
            CancelBtn.RectSelectedColor = Color.RoyalBlue;
            CancelBtn.Size = new Size(93, 36);
            CancelBtn.TabIndex = 25;
            CancelBtn.Text = "Cancel";
            CancelBtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // IssueCardBtn
            // 
            IssueCardBtn.BackColor = Color.White;
            IssueCardBtn.FillColor = Color.FromArgb(28, 53, 94);
            IssueCardBtn.FillHoverColor = SystemColors.HotTrack;
            IssueCardBtn.FillPressColor = SystemColors.HotTrack;
            IssueCardBtn.FillSelectedColor = Color.RoyalBlue;
            IssueCardBtn.Font = new Font("Microsoft Sans Serif", 12F);
            IssueCardBtn.ForePressColor = Color.WhiteSmoke;
            IssueCardBtn.Location = new Point(342, 358);
            IssueCardBtn.Margin = new Padding(2, 2, 2, 2);
            IssueCardBtn.MinimumSize = new Size(1, 1);
            IssueCardBtn.Name = "IssueCardBtn";
            IssueCardBtn.Radius = 20;
            IssueCardBtn.RectColor = Color.FromArgb(28, 53, 94);
            IssueCardBtn.RectHoverColor = Color.FromArgb(28, 53, 94);
            IssueCardBtn.RectPressColor = SystemColors.HotTrack;
            IssueCardBtn.RectSelectedColor = Color.RoyalBlue;
            IssueCardBtn.Size = new Size(134, 36);
            IssueCardBtn.TabIndex = 24;
            IssueCardBtn.Text = "Issue card";
            IssueCardBtn.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiTextBox1
            // 
            uiTextBox1.DoubleValue = 108D;
            uiTextBox1.Font = new Font("Microsoft Sans Serif", 12F);
            uiTextBox1.ForeColor = Color.FromArgb(28, 53, 94);
            uiTextBox1.IntValue = 108;
            uiTextBox1.Location = new Point(282, 289);
            uiTextBox1.MinimumSize = new Size(1, 10);
            uiTextBox1.Name = "uiTextBox1";
            uiTextBox1.Padding = new Padding(4, 3, 4, 3);
            uiTextBox1.Radius = 20;
            uiTextBox1.RectColor = Color.Gray;
            uiTextBox1.ShowText = false;
            uiTextBox1.Size = new Size(194, 37);
            uiTextBox1.TabIndex = 7;
            uiTextBox1.Text = "108";
            uiTextBox1.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox1.Watermark = "";
            // 
            // uiComboBox1
            // 
            uiComboBox1.DataSource = null;
            uiComboBox1.DropDownAutoWidth = true;
            uiComboBox1.FillColor = Color.White;
            uiComboBox1.Font = new Font("Microsoft Sans Serif", 12F);
            uiComboBox1.ForeColor = Color.FromArgb(28, 53, 94);
            uiComboBox1.ItemHoverColor = Color.FromArgb(155, 200, 255);
            uiComboBox1.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            uiComboBox1.Location = new Point(51, 289);
            uiComboBox1.MinimumSize = new Size(44, 0);
            uiComboBox1.Name = "uiComboBox1";
            uiComboBox1.Padding = new Padding(0, 0, 30, 2);
            uiComboBox1.Radius = 20;
            uiComboBox1.RectColor = Color.Gray;
            uiComboBox1.Size = new Size(202, 37);
            uiComboBox1.SymbolSize = 24;
            uiComboBox1.TabIndex = 6;
            uiComboBox1.Text = "     Main Wallet (USD)\n";
            uiComboBox1.TextAlignment = ContentAlignment.MiddleLeft;
            uiComboBox1.Watermark = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(282, 260);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(99, 20);
            label4.TabIndex = 3;
            label4.Text = "Daily limit ($)";
            label4.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(49, 260);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 3;
            label3.Text = "Card type";
            label3.Click += label2_Click;
            // 
            // CreateCardFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(517, 444);
            Controls.Add(roundedPanel1);
            IsMdiContainer = true;
            Margin = new Padding(2, 2, 2, 2);
            MaximizeBox = false;
            Name = "CreateCardFrm";
            ShowIcon = false;
            Text = "CreateCard";
            Load += CreateCardFrm_Load;
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label2;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private Label label1;
        private Sunny.UI.UITextBox CardLabel_txt;
        private Label jkld;
        private Sunny.UI.UIComboBox LinkedWallet_cbo;
        private Customcontrol.RoundedPanel roundedPanel1;
        private Sunny.UI.UIComboBox uiComboBox1;
        private Label label3;
        private Sunny.UI.UITextBox uiTextBox1;
        private Label label4;
        private Sunny.UI.UIButton IssueCardBtn;
        private Sunny.UI.UIButton CancelBtn;
    }
}