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
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9f);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(100, 116, 139);
            area.AxisY.LabelStyle.Enabled = false;
            area.AxisY.LineColor = Color.Transparent;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(235, 238, 243);
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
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
            double[] spd = { 11, 25, 29, 14, 19, 9, 44 };

            for (int i = 0; i < days.Length; i++)
            {
                int idx = income.Points.AddXY(i + 1, inc[i]);
                income.Points[idx].AxisLabel = days[i];

                idx = spending.Points.AddXY(i + 1, spd[i]);
                spending.Points[idx].AxisLabel = days[i];
            }

            // force 7 slots on the X axis
            area.AxisX.Minimum = 0.5;
            area.AxisX.Maximum = 7.5;
            area.AxisX.Interval = 1;

            chart1.Series.Add(income);
            chart1.Series.Add(spending);


        }
        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // draw background + bottom border, then our own content
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            e.Handled = true;

            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var b = e.CellBounds;
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            var row = dataGridView1.Rows[e.RowIndex];
            bool isIn = row.Cells["Icon"].Value?.ToString() == "in";

            if (colName == "Icon")
            {
                int d = 34;
                var circle = new Rectangle(b.X + 8, b.Y + (b.Height - d) / 2, d, d);

                using (var fill = new SolidBrush(isIn ? Color.FromArgb(230, 248, 241)
                                                      : Color.FromArgb(240, 243, 248)))
                    g.FillEllipse(fill, circle);

                // arrow
                int cx = circle.X + d / 2, cy = circle.Y + d / 2;
                using (var pen = new Pen(isIn ? Color.FromArgb(13, 122, 85)
                                              : Color.FromArgb(70, 85, 110), 1.8f))
                {
                    int s = isIn ? 1 : -1; // down = +1, up = -1
                    g.DrawLine(pen, cx, cy - 6 * s, cx, cy + 6 * s);
                    g.DrawLine(pen, cx - 4, cy + 2 * s, cx, cy + 6 * s);
                    g.DrawLine(pen, cx + 4, cy + 2 * s, cx, cy + 6 * s);
                }
            }
            else if (colName == "Details")
            {
                string title = e.Value?.ToString() ?? "";
                string date = e.Value == null ? "" : (row.Cells["Details"].Tag?.ToString() ?? "");

                using (var f1 = new Font("Segoe UI Semibold", 9f))
                using (var f2 = new Font("Segoe UI", 8f))
                {
                    TextRenderer.DrawText(g, title, f1,
                        new Point(b.X + 2, b.Y + 9), Color.FromArgb(30, 36, 50));
                    TextRenderer.DrawText(g, date, f2,
                        new Point(b.X + 2, b.Y + 29), Color.FromArgb(120, 130, 145));
                }
            }
            else if (colName == "Amount")
            {
                string amt = e.Value?.ToString() ?? "";
                Color c = isIn ? Color.FromArgb(13, 122, 85) : Color.FromArgb(30, 36, 50);

                using (var f = new Font("Segoe UI Semibold", 10f))
                    TextRenderer.DrawText(g, amt, f,
                        new Rectangle(b.X, b.Y, b.Width - 6, b.Height), c,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        private void LoadRecentAlerts()
        {
            dataGridView1.CellPainting -= dataGridView1_CellPainting; // avoid double-subscribing
            dataGridView1.CellPainting += dataGridView1_CellPainting;

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Size = new Size(295, 224);
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ColumnHeadersVisible = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(235, 238, 243);
            dataGridView1.RowTemplate.Height = 56;

            // remove the blue selection highlight
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

            dataGridView1.Columns.Add("Icon", "");
            dataGridView1.Columns.Add("Details", "");
            dataGridView1.Columns.Add("Amount", "");

            dataGridView1.Columns["Icon"].Width = 50;
            dataGridView1.Columns["Details"].Width = 160;
            dataGridView1.Columns["Amount"].Width = 85;

            // Icon = "in" or "out", Details = title, date is stored in the cell's Tag
            AddAlert("in", "Deposit", "2026-12-12 16:30", "+200.00");
            AddAlert("out", "Transfer", "2026-12-12 15:20", "-50.00");
            AddAlert("out", "Withdraw", "2026-12-11 14:10", "-100.00");
            AddAlert("in", "Deposit", "2026-12-10 18:45", "+500.00");

            dataGridView1.ClearSelection();
        }

        private void AddAlert(string direction, string type, string date, string amount)
        {
            int i = dataGridView1.Rows.Add(direction, type + " · Main Wallet", amount);
            dataGridView1.Rows[i].Cells["Details"].Tag = date;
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
    }
}
