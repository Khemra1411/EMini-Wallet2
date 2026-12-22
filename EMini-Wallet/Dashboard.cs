using Sunny.UI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace EMini_Wallet
{
    public partial class Dashboard : Form, IPage
    {
        private readonly AlertsList alertsList = new();
        private readonly ComboBox currency = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private WalletStore store = null!;

        public Dashboard() => InitializeComponent();

        void IPage.Connect(Navigation navigation)
        {
            store = navigation.Store;
            navigation.ConnectMenu(uiButton1, uiButton2, uiButton3, uiButton4, uiButton12);
            uiButton11.Click += (_, _) => navigation.Open<History>();
            WalletUI.Watch(this, RefreshData);
        }

        private void SetRoundedCorners(int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            var r = new Rectangle(0, 0, this.Width, this.Height);

            path.AddArc(r.X, r.Y, d, d, 180, 90);                      // top-left
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);              // top-right
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);       // bottom-right
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);              // bottom-left
            path.CloseFigure();

            this.Region = new Region(path);
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            SetRoundedCorners(20);
            uiLabel3.Visible = false;
            uiLabel4.Text = "Total balance";
            uiLabel16.Text = "Quick actions";
            uiLabel21.Text = "Recent activity";
            currency.SetBounds(uiLabel3.Left, uiLabel3.Top, 125, 30);
            currency.Items.AddRange(new object[] { "USD", "KHR" });
            currency.SelectedIndex = 0;
            uiPanel2.Controls.Add(currency);
            currency.SelectedIndexChanged += (_, _) => WalletUI.Try(this, RefreshData);
            alertsList.Location = dataGridView1.Location;
            alertsList.Size = new Size(295, 224);
            uiPanel9.Controls.Add(alertsList);
            dataGridView1.Visible = false;
            uiLabel5.Text = uiLabel8.Text = uiLabel11.Text = uiLabel22.Text = uiPanel10.Text = "";
        }

        private void RefreshData()
        {
            var unit = currency.Text;
            var wallets = store.Wallets().Where(w => w.Currency == unit).ToList();
            var rows = store.History().Where(r => r.Currency == unit).ToList();
            var month = rows.Where(r => r.Posted && r.Date >= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
            uiLabel22.Text = store.User.Name;
            uiPanel10.Text = store.User.Name[..1].ToUpperInvariant();
            uiLabel5.Text = wallets.Sum(w => w.Balance).ToString("N2");
            uiLabel6.Text = $"{wallets.Count} wallets · {unit}";
            uiLabel8.Text = month.Where(r => r.Type == "Deposit").Sum(r => r.Delta).ToString("N2");
            uiLabel11.Text = month.Where(r => r.Delta < 0).Sum(r => -r.Delta).ToString("N2");
            uiLabel14.Text = rows.Where(r => r.Status.Equals("pending", StringComparison.OrdinalIgnoreCase))
                .Select(r => r.Reference).Distinct().Count().ToString();
            uiLabel13.Text = $"Pending · {unit}";
            uiLabel7.Text = uiLabel10.Text = $"This month · {unit}";
            uiLabel20.Text = $"Last 7 days · {unit}";
            alertsList.Clear();
            foreach (var row in rows.Take(4))
                alertsList.AddAlert(row.Delta > 0, row.Type + " · " + row.Wallet,
                    row.Date.ToString("yyyy-MM-dd HH:mm"), row.Delta.ToString("+0.00;-0.00"));
            LoadIncomeSpendingChart(rows);
        }

        private void ShowAction(Form dialog) => WalletUI.ActionDialog(this, store, dialog, RefreshData, currency: currency.Text);

        private void LoadIncomeSpendingChart(List<ActivityRow> rows)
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

            var dates = Enumerable.Range(-6, 7).Select(i => DateTime.Today.AddDays(i)).ToArray();
            var days = dates.Select(d => d.ToString("ddd")).ToArray();
            var posted = rows.Where(r => r.Posted).ToLookup(r => r.Date.Date);
            var inc = dates.Select(d => posted[d].Where(r => r.Delta > 0).Sum(r => r.Delta)).ToArray();
            var spd = dates.Select(d => -posted[d].Where(r => r.Delta < 0).Sum(r => r.Delta)).ToArray();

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

        private void uiButton12_Click(object sender, EventArgs e)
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

                using (var f = new LogOutFrm())
                {
                    if (f.ShowDialog(overlay) == DialogResult.OK)
                    {
                        // save and refresh
                    }
                }
            }
        }

        private void uiPanel1_Click_1(object sender, EventArgs e)
        {

        }
        private void uiButton11_Click(object sender, EventArgs e)
        {
            //History history = new History();
            //history.Show();
            //this.Hide();
        }
        private void uiLabel1_Click(object sender, EventArgs e) { }
        private void uiLabel3_Click(object sender, EventArgs e) { }
        private void uiLabel18_Click(object sender, EventArgs e) { }
        private void btnDeposit_Click_Click(object sender, EventArgs e) { }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            //MyWalletFrm myWalletFrm = new MyWalletFrm();
            //myWalletFrm.Show();
            //this.Hide();
        }

        private void uiButton4_Click(object sender, EventArgs e)
        {
            //CardFrm cardFrm = new CardFrm();
            //cardFrm.Show();
            //this.Hide();
        }
    }   // closes class Dashboard
}       // closes namespace EMini_Wallet
