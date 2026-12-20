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
            CardLabel_txt.ScrollBarStyleInherited = false;
            CardLabel_txt.ShowText = false;
            CardLabel_txt.Size = new Size(448, 61);
            CardLabel_txt.TabIndex = 4;
            CardLabel_txt.Text = "   e.g. Online Subscriptions";
            CardLabel_txt.TextAlignment = ContentAlignment.MiddleLeft;
            CardLabel_txt.Watermark = "";
            // 
            // CreateCardFrm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1214, 1007);
            Controls.Add(CardLabel_txt);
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
    }
}