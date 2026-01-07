using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    public class frmCustomInput : Form
    {
        private TextBox txtInput;
        private Button btnOk;
        private Button btnCancel;
        public string InputValue { get; private set; }

        public frmCustomInput(string message, string title)
        {
            this.Text = title;
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(32, 32, 32);

            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.Location = new Point(20, 30);
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.White;
            lblMessage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.Controls.Add(lblMessage);

            txtInput = new TextBox();
            txtInput.Location = new Point(20, 70);
            txtInput.Size = new Size(340, 30);
            txtInput.Font = new Font("Segoe UI", 11F);
            txtInput.BackColor = Color.FromArgb(64, 64, 64);
            txtInput.ForeColor = Color.White;
            txtInput.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtInput);

            btnOk = new Button();
            btnOk.Text = "OK";
            btnOk.Location = new Point(140, 115);
            btnOk.Size = new Size(100, 35);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.BackColor = Color.FromArgb(192, 57, 43); 
            btnOk.ForeColor = Color.White;
            btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOk.Cursor = Cursors.Hand;
            btnOk.Click += (s, e) => { InputValue = txtInput.Text; this.DialogResult = DialogResult.OK; this.Close(); };
            btnOk.MouseEnter += (s, e) => btnOk.BackColor = ControlPaint.Light(btnOk.BackColor);
            btnOk.MouseLeave += (s, e) => btnOk.BackColor = Color.FromArgb(192, 57, 43);
            this.Controls.Add(btnOk);

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(260, 115);
            btnCancel.Size = new Size(100, 35);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Color.FromArgb(64, 64, 64);
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = ControlPaint.Light(btnCancel.BackColor);
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.FromArgb(64, 64, 64);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        public static string Show(string message, string title)
        {
            using (var frm = new frmCustomInput(message, title))
            {
                return frm.ShowDialog() == DialogResult.OK ? frm.InputValue : "";
            }
        }
    }
}
