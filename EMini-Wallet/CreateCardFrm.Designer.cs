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
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(124, 135, 150);
            label2.Location = new Point(93, 140);
            label2.Name = "label2";
            label2.Size = new Size(457, 30);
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
            bigLabel1.Location = new Point(86, 80);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(346, 60);
            bigLabel1.TabIndex = 2;
            bigLabel1.Text = "Create new card";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(124, 135, 150);
            label1.Location = new Point(93, 207);
            label1.Name = "label1";
            label1.Size = new Size(111, 30);
            label1.TabIndex = 3;
            label1.Text = "Card label";
            label1.Click += label2_Click;
            // 
            // CardLabel_txt
            // 
            CardLabel_txt.Font = new Font("Microsoft Sans Serif", 12F);
            CardLabel_txt.ForeColor = Color.Gray;
            CardLabel_txt.Location = new Point(102, 255);
            CardLabel_txt.Margin = new Padding(4, 5, 4, 5);
            CardLabel_txt.MinimumSize = new Size(1, 16);
            CardLabel_txt.Name = "CardLabel_txt";
            CardLabel_txt.Padding = new Padding(5);
            CardLabel_txt.Radius = 20;
            CardLabel_txt.RectColor = Color.Gray;
            CardLabel_txt.ShowText = false;
            CardLabel_txt.Size = new Size(610, 61);
            CardLabel_txt.TabIndex = 4;
            CardLabel_txt.Text = "   e.g. Online Subscriptions";
            CardLabel_txt.TextAlignment = ContentAlignment.MiddleLeft;
            CardLabel_txt.Watermark = "";
            // 
            // jkld
            // 
            jkld.AutoSize = true;
            jkld.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            jkld.ForeColor = Color.FromArgb(124, 135, 150);
            jkld.Location = new Point(93, 340);
            jkld.Name = "jkld";
            jkld.Size = new Size(138, 30);
            jkld.TabIndex = 3;
            jkld.Text = "Linked wallet";
            jkld.Click += label2_Click;
            // 
            // LinkedWallet_cbo
            // 
            LinkedWallet_cbo.DataSource = null;
            LinkedWallet_cbo.FillColor = Color.White;
            LinkedWallet_cbo.Font = new Font("Microsoft Sans Serif", 12F);
            LinkedWallet_cbo.ForeColor = Color.Gray;
            LinkedWallet_cbo.ItemHoverColor = Color.FromArgb(155, 200, 255);
            LinkedWallet_cbo.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            LinkedWallet_cbo.Location = new Point(105, 390);
            LinkedWallet_cbo.Margin = new Padding(4, 5, 4, 5);
            LinkedWallet_cbo.MinimumSize = new Size(63, 0);
            LinkedWallet_cbo.Name = "LinkedWallet_cbo";
            LinkedWallet_cbo.Padding = new Padding(0, 0, 30, 2);
            LinkedWallet_cbo.Radius = 20;
            LinkedWallet_cbo.RectColor = Color.Gray;
            LinkedWallet_cbo.Size = new Size(610, 61);
            LinkedWallet_cbo.SymbolSize = 24;
            LinkedWallet_cbo.TabIndex = 5;
            LinkedWallet_cbo.Text = "     Main Wallet (USD)\n";
            LinkedWallet_cbo.TextAlignment = ContentAlignment.MiddleLeft;
            LinkedWallet_cbo.Watermark = "";
            LinkedWallet_cbo.SelectedIndexChanged += uiComboBox1_SelectedIndexChanged;
            // 
            // CreateCardFrm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 728);
            Controls.Add(LinkedWallet_cbo);
            Controls.Add(CardLabel_txt);
            Controls.Add(jkld);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(bigLabel1);
            Name = "CreateCardFrm";
            Text = "CreateCard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private Label label1;
        private Sunny.UI.UITextBox CardLabel_txt;
        private Label jkld;
        private Sunny.UI.UIComboBox LinkedWallet_cbo;
    }
}