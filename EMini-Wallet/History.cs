using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace EMini_Wallet
{
    public partial class History : Form, IPage
    {
        public History()
        {
            InitializeComponent();
            SetRoundedCorners(20);
            var receipt = CollectionUI.Button("ViewReceipt", "View receipt", new(767, 74, 146, 35), true);
            receipt.Enabled = false;
            uiPanel2.Controls.Add(receipt);
            uiLabel3.Text = "Select a transaction to view its receipt or details.";
            dgvTransactions.SelectionChanged += (_, _) =>
            {
                var row = SelectedTransaction();
                receipt.Enabled = row != null;
                receipt.Text = row is { Posted: false } ? "View details" : "View receipt";
            };
            receipt.Click += (_, _) => OpenReceipt();
            dgvTransactions.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) OpenReceipt();
            };
            dgvTransactions.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                OpenReceipt();
            };
        }

        private ActivityRow? SelectedTransaction() => dgvTransactions.SelectedRows.Count == 1
            ? dgvTransactions.SelectedRows[0].Tag as ActivityRow : null;

        private void OpenReceipt()
        {
            if (SelectedTransaction() is { } row) ReceiptForm.Open(this, row);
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

        private void uiComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void History_Load(object sender, EventArgs e)
        {
            SetupGrid();
            dgvTransactions.Columns.Add("colNote", "Note");
            dgvTransactions.DefaultCellStyle.Padding = new Padding(3);
            dgvTransactions.ColumnHeadersDefaultCellStyle.Padding = new Padding(3);
            foreach (DataGridViewColumn column in dgvTransactions.Columns) column.MinimumWidth = 110;
            dgvTransactions.Columns["colDate"]!.MinimumWidth = 145;
            dgvTransactions.Columns["colAmount"]!.MinimumWidth = 145;
        }
        private void SetupGrid()
        {
            var g = dgvTransactions;
            g.Size = new Size(978, 360);

            // clean look
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // header
            // header
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; // important
            g.ColumnHeadersHeight = 50;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);

            // rows
            g.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            g.RowTemplate.Height = 54;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            // columns
            g.Columns.Clear();
            g.Columns.Add("colDate", "Date");
            g.Columns.Add("colRef", "Reference ID");
            g.Columns.Add("colWallet", "Wallet");
            g.Columns.Add("colType", "Type");
            g.Columns.Add("colAmount", "Amount");
            g.Columns.Add("colStatus", "Status");

            StyleGrid(false);
            g.Columns["colRef"]!.DefaultCellStyle.Font = new Font("Consolas", 8.5F);

            g.Columns["colType"]!.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);

            g.Columns["colAmount"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns["colAmount"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns["colAmount"]!.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);

            g.Columns["colStatus"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns["colStatus"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn c in g.Columns)
                c.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private List<ActivityRow> rows = new();
        private List<Wallet> wallets = new();
        private bool loading;

        void IPage.Connect(Navigation navigation)
        {
            navigation.ConnectMenu(uiButton1, uiButton2, uiButton3, uiButton4, uiButton12);
            WalletUI.Fill(uiComboBox2, new[] { "All Types", "Deposit", "Transfer", "Withdraw" });
            WalletUI.Fill(uiComboBox3, new[] { "All Statuses", "Completed", "Pending", "Success", "Failed" });
            uiTextBox1.TextChanged += (_, _) => Filter();
            uiComboBox1.SelectedIndexChanged += (_, _) => Filter();
            uiComboBox2.SelectedIndexChanged += (_, _) => Filter();
            uiComboBox3.SelectedIndexChanged += (_, _) => Filter();
            uiButton5.Click += (_, _) => Export();
            WalletUI.Watch(this, navigation.Store.Preferences, () =>
            {
                DisplayHistory(navigation.Store.Wallets(includeDeleted: true), navigation.Store.History());
            }, StyleGrid);
        }

        internal void DisplayHistory(List<Wallet> latest, List<ActivityRow> history)
        {
            if (latest.SequenceEqual(wallets) && history.SequenceEqual(rows) && uiComboBox1.Items.Count == wallets.Count + 1) return;
            loading = true;
            int index = uiComboBox1.SelectedIndex;
            wallets = latest;
            rows = history;
            WalletUI.Fill(uiComboBox1, wallets.Select(w => w.Caption).Prepend("All Wallets"), index);
            loading = false;
            Filter();
        }

        private void StyleGrid(bool dark)
        {
            var g = dgvTransactions;
            var header = g.ColumnHeadersDefaultCellStyle;
            var cells = g.DefaultCellStyle;
            var muted = dark ? WalletTheme.Muted : Color.FromArgb(100, 116, 139);
            g.GridColor = dark ? WalletTheme.Line : Color.FromArgb(235, 238, 243);
            g.BackgroundColor = cells.BackColor = dark ? WalletTheme.Surface : Color.White;
            header.BackColor = header.SelectionBackColor = g.BackgroundColor;
            header.ForeColor = header.SelectionForeColor = muted;
            g.Columns["colRef"]!.DefaultCellStyle.ForeColor = muted;
            cells.ForeColor = cells.SelectionForeColor = dark ? WalletTheme.Text : Color.FromArgb(30, 41, 59);
            cells.SelectionBackColor = dark ? WalletTheme.Line : Color.FromArgb(241, 245, 249);
            foreach (DataGridViewRow row in g.Rows)
                if (row.Cells["colAmount"].HasStyle)
                    row.Cells["colAmount"].Style.ForeColor = dark ? WalletTheme.Positive : Color.SeaGreen;
        }

        private void Filter()
        {
            if (loading || dgvTransactions.Columns.Count == 0) return;
            dgvTransactions.Rows.Clear();
            var search = uiTextBox1.Text.Trim();
            foreach (var row in rows)
            {
                if (uiComboBox1.SelectedIndex > 0 && wallets[uiComboBox1.SelectedIndex - 1].Id != row.WalletId) continue;
                if (uiComboBox2.SelectedIndex > 0 && !row.Type.Equals(uiComboBox2.Text, StringComparison.OrdinalIgnoreCase)) continue;
                if (uiComboBox3.SelectedIndex > 0 && !row.Status.Equals(uiComboBox3.Text, StringComparison.OrdinalIgnoreCase)) continue;
                if (!$"{row.Note} {row.Reference} {row.Type} {row.Wallet}".Contains(search, StringComparison.OrdinalIgnoreCase)) continue;
                var i = dgvTransactions.Rows.Add(row.Date.ToString("yyyy-MM-dd HH:mm"), row.Reference,
                    row.Wallet, row.Type, row.Amount, row.Status, row.Note);
                dgvTransactions.Rows[i].Tag = row;
                if (row.Delta > 0) dgvTransactions.Rows[i].Cells["colAmount"].Style.ForeColor = WalletTheme.IsDark(this) ? WalletTheme.Positive : Color.SeaGreen;
            }
            dgvTransactions.ClearSelection();
        }

        private void Export()
        {
            using var dialog = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "Transactions.csv" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            static string Escape(string value)
            {
                if (value.TrimStart().FirstOrDefault() is '=' or '+' or '-' or '@') value = "'" + value;
                return '"' + value.Replace("\"", "\"\"") + '"';
            }
            try
            {
                using var file = new StreamWriter(dialog.FileName, false, Encoding.UTF8);
                file.WriteLine("Date,Reference,Wallet,Type,Amount,Status,Note");
                foreach (DataGridViewRow row in dgvTransactions.Rows)
                    file.WriteLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => Escape(c.Value?.ToString() ?? ""))));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message);
            }
        }

        private void uiPanel2_Click(object sender, EventArgs e)
        {

        }

        private void uiButton6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            //Dashboard dashboard = new Dashboard();
            //dashboard.Show();
            //this.Hide();
            // Handled by Navigation.
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void uiButton4_Click(object sender, EventArgs e)
        {
        //    CardFrm card = new CardFrm();
        //    card.Show();
        //    this.Hide();
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            //MyWalletFrm myWalletFrm = new MyWalletFrm();
            //myWalletFrm.Show();
            //this.Hide();
        }
    }
}
