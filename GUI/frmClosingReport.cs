using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;

namespace GUI
{
    public partial class frmClosingReport : Form
    {
        private ClosingReportDTO _report;

        public frmClosingReport(ClosingReportDTO report)
        {
            _report = report;
            InitializeComponent();
            SetupUI();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Closing Report";
        }

        private void SetupUI()
        {
            Color darkBg = Color.FromArgb(32, 32, 32);
            Color darkerBg = Color.FromArgb(24, 24, 24);
            Color accentRed = Color.FromArgb(192, 57, 43);

            this.BackColor = darkBg;

            Label lblTitle = new Label();
            lblTitle.Text = "SHIFT CLOSING REPORT";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = false;
            lblTitle.Top = 20;
            lblTitle.Left = 0;
            lblTitle.Width = this.Width;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            Label lblStaff = new Label();
            lblStaff.Text = $"Staff: {_report.StaffName} | Date: {_report.ReportDate:dd/MM/yyyy HH:mm}";
            lblStaff.Font = new Font("Segoe UI", 10F);
            lblStaff.ForeColor = Color.DarkGray;
            lblStaff.AutoSize = false;
            lblStaff.Top = 60;
            lblStaff.Left = 0;
            lblStaff.Width = this.Width;
            lblStaff.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblStaff);

            Panel pnlSummary = new Panel();
            pnlSummary.Location = new Point(50, 100);
            pnlSummary.Size = new Size(400, 120);
            pnlSummary.BackColor = darkerBg;
            this.Controls.Add(pnlSummary);

            Label lblTotalRev = new Label();
            lblTotalRev.Text = $"Total Revenue:\n{_report.TotalRevenue:N0} VND";
            lblTotalRev.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalRev.ForeColor = Color.Yellow;
            lblTotalRev.AutoSize = false;
            lblTotalRev.Dock = DockStyle.Top;
            lblTotalRev.Height = 60;
            lblTotalRev.TextAlign = ContentAlignment.MiddleCenter;
            pnlSummary.Controls.Add(lblTotalRev);

            Label lblTotalCount = new Label();
            lblTotalCount.Text = $"Orders: {_report.TotalInvoices}";
            lblTotalCount.Font = new Font("Segoe UI", 12F);
            lblTotalCount.ForeColor = Color.White;
            lblTotalCount.AutoSize = false;
            lblTotalCount.Dock = DockStyle.Fill;
            lblTotalCount.TextAlign = ContentAlignment.MiddleCenter;
            pnlSummary.Controls.Add(lblTotalCount);

            DataGridView dgv = new DataGridView();
            dgv.Location = new Point(50, 240);
            dgv.Size = new Size(400, 200);
            dgv.BackgroundColor = darkerBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = darkerBg;
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            
            dgv.Columns.Add("Method", "Payment Method");
            dgv.Columns.Add("Count", "Qty");
            dgv.Columns.Add("Amount", "Amount");
            
            dgv.Columns["Amount"].DefaultCellStyle.Format = "N0";

            this.Controls.Add(dgv);

            foreach (var item in _report.PaymentSummary)
            {
                dgv.Rows.Add(item.Method, item.Count, item.Amount);
            }

            Button btnCancel = new Button();
            btnCancel.Text = "CONTINUE WORKING";
            btnCancel.Size = new Size(160, 45);
            btnCancel.Location = new Point(50, 480);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Color.FromArgb(60, 60, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);

            Button btnConfirm = new Button();
            btnConfirm.Text = "CONFIRM & EXIT";
            btnConfirm.Size = new Size(160, 45);
            btnConfirm.Location = new Point(290, 480);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.BackColor = accentRed;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Click += BtnConfirm_Click;
            this.Controls.Add(btnConfirm);
        }

        private void LoadData()
        {
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show(
                "Are you sure you want to end this session and close the application?", 
                "Confirm Closing", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
