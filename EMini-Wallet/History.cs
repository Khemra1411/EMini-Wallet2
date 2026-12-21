using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using System.Windows.Forms;

namespace EMini_Wallet
{
    public partial class History : Form
    {
        public History()
        {
            InitializeComponent();
        }

        private void uiComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void History_Load(object sender, EventArgs e)
        {
            SetupGrid();
            LoadTransactions();
        }
        private void SetupGrid()
        {
            var g = dgvTransactions;
            g.Size = new Size(978, 360);

            // clean look
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(235, 238, 243);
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
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(100, 116, 139);

            // rows
            g.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            g.RowTemplate.Height = 54;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);

            // columns
            g.Columns.Clear();
            g.Columns.Add("colDate", "Date");
            g.Columns.Add("colRef", "Reference ID");
            g.Columns.Add("colWallet", "Wallet");
            g.Columns.Add("colType", "Type");
            g.Columns.Add("colAmount", "Amount");
            g.Columns.Add("colStatus", "Status");

            g.Columns["colRef"].DefaultCellStyle.Font = new Font("Consolas", 8.5F);
            g.Columns["colRef"].DefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);

            g.Columns["colType"].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);

            g.Columns["colAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns["colAmount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns["colAmount"].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);

            g.Columns["colStatus"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns["colStatus"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn c in g.Columns)
                c.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void LoadTransactions()
        {
            var g = dgvTransactions;
            g.Rows.Clear();

            g.Rows.Add("2026-12-12 16:30", "TXN-20261212-1630", "Main Wallet", "Deposit", "+200.00", "Success");
            g.Rows.Add("2026-12-12 15:20", "TXN-20261212-1520", "Main Wallet", "Transfer", "-50.00", "Completed");
            g.Rows.Add("2026-12-11 14:10", "TXN-20261211-1410", "Main Wallet", "Withdraw", "-100.00", "Completed");
            g.Rows.Add("2026-12-10 18:45", "TXN-20261210-1845", "Main Wallet", "Deposit", "+500.00", "Success");

            // color the amount and status
            foreach (DataGridViewRow row in g.Rows)
            {
                string amount = row.Cells["colAmount"].Value.ToString();
                row.Cells["colAmount"].Style.ForeColor = amount.StartsWith("+")
                    ? Color.FromArgb(4, 120, 87)      // green for money in
                    : Color.FromArgb(15, 23, 42);     // dark for money out

                string status = row.Cells["colStatus"].Value.ToString();
                row.Cells["colStatus"].Style.ForeColor = status == "Success"
                    ? Color.FromArgb(4, 120, 87)
                    : Color.FromArgb(71, 85, 105);
            }

            g.ClearSelection();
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
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}
