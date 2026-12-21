using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace EMini_Wallet
{
    public partial class Dashboard : Form
    {
        private AlertsList alertsList;
        public Dashboard()
        {
            InitializeComponent();
        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void uiLabel1_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // your code here
        }

        private void uiLabel3_Click(object sender, EventArgs e)
        {

        }

        private void uiLabel18_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadRecentAlerts();
            LoadIncomeSpendingChart();

        }
        private void LoadRecentAlerts()
        {
            if (alertsList == null)
            {
                alertsList = new AlertsList
                {
                    Location = dataGridView1.Location,
                    Size = new Size(295, 224)
                };
                dataGridView1.Parent.Controls.Add(alertsList);
                alertsList.BringToFront();
                dataGridView1.Visible = false;
            }

            alertsList.Clear();
            AddAlert(true, "Deposit", "2026-12-12 16:30", "+200.00");
            AddAlert(false, "Transfer", "2026-12-12 15:20", "-50.00");
            AddAlert(false, "Withdraw", "2026-12-11 14:10", "-100.00");
            AddAlert(true, "Deposit", "2026-12-10 18:45", "+500.00");
        }

        private void AddAlert(bool isIn, string type, string date, string amount)
        {
            alertsList.AddAlert(isIn, type + " · Main Wallet", date, amount);
        }
        private void LoadIncomeSpendingChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Legends.Clear();
            chart1.Titles.Clear();

            chart1.Size = new Size(659, 200);
            chart1.BackColor = Color.White;
            chart1.BorderlineWidth = 0;

            var area = new ChartArea("main");
            area.BackColor = Color.White;

            // X axis: 7 slots, labels come from CustomLabels below
            area.AxisX.Minimum = 0.5;
            area.AxisX.Maximum = 7.5;
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisX.LabelStyle.Enabled = true;    // FIXED: must be true or the day names are hidden
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9f);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(100, 116, 139);
            area.AxisX.IsLabelAutoFit = false;

            // Y axis: hidden, faint dashed lines only
            area.AxisY.LabelStyle.Enabled = false;
            area.AxisY.LineColor = Color.Transparent;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(235, 238, 243);
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;

            // leave room at the bottom for the day names
            area.InnerPlotPosition = new ElementPosition(2, 4, 96, 78);

            chart1.ChartAreas.Add(area);

            var income = new Series("Income")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(16, 42, 67),
                ChartArea = "main"
            };
            var spending = new Series("Spending")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(203, 213, 225),
                ChartArea = "main"
            };
            income["PointWidth"] = "0.7";
            spending["PointWidth"] = "0.7";

            string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            double[] inc = { 35, 149, 26, 59, 48, 23, 11 };
            double[] spd = { 11, 25, 29, 149, 19, 9, 44 };

            for (int i = 0; i < days.Length; i++)
            {
                income.Points.AddXY(i + 1, inc[i]);
                spending.Points.AddXY(i + 1, spd[i]);

                // day name centered under slot i+1
                var label = new CustomLabel(i + 0.5, i + 1.5, days[i], 0, LabelMarkStyle.None);
                label.ForeColor = Color.FromArgb(100, 116, 139);
                area.AxisX.CustomLabels.Add(label);
            }

            chart1.Series.Add(income);
            chart1.Series.Add(spending);
        }



        private void btnDeposit_Click_Click(object sender, EventArgs e)
        {

            using (var overlay = new Form())
            {
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.BackColor = Color.Black;
                overlay.Opacity = 0.5;
                overlay.ShowInTaskbar = false;
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.Bounds = this.Bounds;          // cover the dashboard
                overlay.Show(this);

                using (var f = new Deposit())
                {
                    if (f.ShowDialog(overlay) == DialogResult.OK)
                    {
                        // save and refresh
                    }
                }
            }   // overlay closes automatica
        }

        private void btnDeposit_Click2_Click(object sender, EventArgs e)
        {

            using (var overlay = new Form())
            {
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.BackColor = Color.Black;
                overlay.Opacity = 0.5;
                overlay.ShowInTaskbar = false;
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.Bounds = this.Bounds;          // cover the dashboard
                overlay.Show(this);

                using (var f = new Deposit())
                {
                    if (f.ShowDialog(overlay) == DialogResult.OK)
                    {
                        // save and refresh
                    }
                }
            }
        }

        private void uiButton8_Click(object sender, EventArgs e)
        {
            using (var overlay = new Form())
            {
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.BackColor = Color.Black;
                overlay.Opacity = 0.5;
                overlay.ShowInTaskbar = false;
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.Bounds = this.Bounds;          // cover the dashboard
                overlay.Show(this);

                using (var f = new Send())
                {
                    if (f.ShowDialog(overlay) == DialogResult.OK)
                    {
                        // save and refresh
                    }
                }
            }
        }

        private void btnSend_Click2_Click(object sender, EventArgs e)
        {
            using (var overlay = new Form())
            {
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.BackColor = Color.Black;
                overlay.Opacity = 0.5;
                overlay.ShowInTaskbar = false;
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.Bounds = this.Bounds;          // cover the dashboard
                overlay.Show(this);

                using (var f = new Send())
                {
                    if (f.ShowDialog(overlay) == DialogResult.OK)
                    {
                        // save and refresh
                    }
                }
            }
        }

        private void btnWithdrawal_Click_Click(object sender, EventArgs e)
        {
            using (var overlay = new Form())
            {
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.BackColor = Color.Black;
                overlay.Opacity = 0.5;
                overlay.ShowInTaskbar = false;
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.Bounds = this.Bounds;          // cover the dashboard
                overlay.Show(this);

                using (var f = new Withdraw())
                {
                    if (f.ShowDialog(overlay) == DialogResult.OK)
                    {
                        // save and refresh
                    }
                }
            }
        }

        private void btnAddcard_Click_Click(object sender, EventArgs e)
        {
            using (var overlay = new Form())
            {
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.BackColor = Color.Black;
                overlay.Opacity = 0.5;
                overlay.ShowInTaskbar = false;
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.Bounds = this.Bounds;          // cover the dashboard
                overlay.Show(this);

                using (var f = new Addwallet())
                {
                    if (f.ShowDialog(overlay) == DialogResult.OK)
                    {
                        // save and refresh
                    }
                }
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void uiButton5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {
            History history = new History();
            history.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void uiPanel2_Click(object sender, EventArgs e)
        {

        }
    }
}
