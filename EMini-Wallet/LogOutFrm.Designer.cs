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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            roundedPanel1 = new EMini_Wallet.Customcontrol.RoundedPanel();
            roundedPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(28, 53, 94);
            label1.Location = new Point(33, 24);
            label1.Name = "label1";
            label1.Size = new Size(431, 50);
            label1.TabIndex = 0;
            label1.Text = "Log out of your PayPocket ?";
            label1.UseCompatibleTextRendering = true;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(33, 74);
            label2.Name = "label2";
            label2.Size = new Size(433, 33);
            label2.TabIndex = 0;
            label2.Text = "You can sign back in at any time. For security,";
            label2.UseCompatibleTextRendering = true;
            label2.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.ForeColor = Color.Gray;
            label3.Location = new Point(33, 107);
            label3.Name = "label3";
            label3.Size = new Size(312, 33);
            label3.TabIndex = 0;
            label3.Text = "this will close your active session";
            label3.UseCompatibleTextRendering = true;
            label3.Click += label1_Click;
            // 
            // roundedPanel1
            // 
            roundedPanel1.Controls.Add(label1);
            roundedPanel1.Controls.Add(label3);
            roundedPanel1.Controls.Add(label2);
            roundedPanel1.Location = new Point(56, 52);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(647, 324);
            roundedPanel1.TabIndex = 1;
            // 
            // LogOutFrm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 455);
            Controls.Add(roundedPanel1);
            Name = "LogOutFrm";
            Text = "LogOutFrm";
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Customcontrol.RoundedPanel roundedPanel1;
    }
}