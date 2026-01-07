using System;
using System.Windows.Forms;
using System.Drawing;

namespace GUI
{
    public partial class frmVoucherInput : Form
    {
        public string VoucherCode { get; private set; }
        public string VoucherPIN { get; private set; }

        private TextBox txtCode;
        private TextBox txtPIN;
        private Button btnOk;
        private Button btnCancel;

        public frmVoucherInput()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Enter Voucher";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(32, 32, 32);

            Label lblCode = new Label();
            lblCode.Text = "Voucher Code:";
            lblCode.Location = new Point(30, 30);
            lblCode.AutoSize = true;
            lblCode.ForeColor = Color.White;
            lblCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.Controls.Add(lblCode);

            txtCode = new TextBox();
            txtCode.Location = new Point(30, 55);
            txtCode.Size = new Size(270, 25);
            txtCode.BackColor = Color.FromArgb(64,64,64);
            txtCode.ForeColor = Color.White;
            txtCode.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtCode);

            Label lblPIN = new Label();
            lblPIN.Text = "PIN (6 digits):";
            lblPIN.Location = new Point(30, 95);
            lblPIN.AutoSize = true;
            lblPIN.ForeColor = Color.White;
            lblPIN.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.Controls.Add(lblPIN);

            txtPIN = new TextBox();
            txtPIN.Location = new Point(30, 120);
            txtPIN.Size = new Size(270, 25);
            txtPIN.PasswordChar = '*';
            txtPIN.MaxLength = 6;
            txtPIN.BackColor = Color.FromArgb(64,64,64);
            txtPIN.ForeColor = Color.White;
            txtPIN.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtPIN);

            btnOk = new Button();
            btnOk.Text = "Apply";
            btnOk.Location = new Point(50, 170);
            btnOk.Size = new Size(100, 35);
            btnOk.BackColor = Color.FromArgb(192, 57, 43); 
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            this.Controls.Add(btnOk);

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(180, 170);
            btnCancel.Size = new Size(100, 35);
            btnCancel.BackColor = Color.Gray;
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;

            StyleButton(btnOk, Color.FromArgb(192, 57, 43));
            StyleButton(btnCancel, Color.FromArgb(64, 64, 64));
        }

        private void StyleButton(Button btn, Color backColor)
        {
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(backColor);
            btn.MouseLeave += (s, e) => btn.BackColor = backColor;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Please enter voucher code.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPIN.Text) || txtPIN.Text.Length != 6) 
            {
                 MessageBox.Show("Please enter a valid 6-digit PIN.");
                 return;
            }

            VoucherCode = txtCode.Text.Trim();
            VoucherPIN = txtPIN.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
