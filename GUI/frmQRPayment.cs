using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmQRPayment : Form
    {
        private decimal _amount;
        private string _content;
        private frmCustomerView _customerScreen;

        private const string BANK_ID = "MB"; 
        private const string ACCOUNT_NO = "0000123456789"; 
        private const string ACCOUNT_NAME = "CGV DEMO"; 

        private PictureBox pbQR;
        private Label lblStatus;
        private Button btnConfirm;
        private Button btnCancel;

        public frmQRPayment(decimal amount, string content, frmCustomerView customerScreen = null)
        {
            _amount = amount;
            _content = content;
            _customerScreen = customerScreen;
            InitializeComponent();
            SetupUI();
            LoadQR();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(400, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Scan QR to Pay";
        }

        private void SetupUI()
        {
            Color darkBg = Color.FromArgb(32, 32, 32);
            Color darkerBg = Color.FromArgb(24, 24, 24);
            Color accentRed = Color.FromArgb(192, 57, 43);

            this.BackColor = darkBg;

            Label lblTitle = new Label();
            lblTitle.Text = "PAYMENT QR";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = false;
            lblTitle.Top = 20;
            lblTitle.Left = 0;
            lblTitle.Width = this.Width;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            Label lblAmount = new Label();
            lblAmount.Text = $"{_amount:N0} VND";
            lblAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblAmount.ForeColor = Color.Yellow;
            lblAmount.AutoSize = false;
            lblAmount.Top = 60;
            lblAmount.Left = 0;
            lblAmount.Width = this.Width;
            lblAmount.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblAmount);

            pbQR = new PictureBox();
            pbQR.Size = new Size(300, 300);
            pbQR.Location = new Point((this.Width - pbQR.Width) / 2 - 8, 110); 
            pbQR.SizeMode = PictureBoxSizeMode.Zoom;
            pbQR.BackColor = Color.White;
            pbQR.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(pbQR);

            lblStatus = new Label();
            lblStatus.Text = "Loading QR Code...";
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblStatus.ForeColor = Color.LightGray;
            lblStatus.AutoSize = false;
            lblStatus.Top = 420;
            lblStatus.Left = 0;
            lblStatus.Width = this.Width;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblStatus);

            btnCancel = new Button();
            btnCancel.Text = "CANCEL";
            btnCancel.Size = new Size(120, 45);
            btnCancel.Location = new Point(50, 455);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Color.FromArgb(60, 60, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => { 
                if (_customerScreen != null && !_customerScreen.IsDisposed) _customerScreen.HideQR();
                this.DialogResult = DialogResult.Cancel; 
                this.Close(); 
            };
            this.Controls.Add(btnCancel);

            btnConfirm = new Button();
            btnConfirm.Text = "I HAVE PAID";
            btnConfirm.Size = new Size(160, 45);
            btnConfirm.Location = new Point(190, 455); 
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.BackColor = accentRed;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Click += BtnConfirm_Click;
            this.Controls.Add(btnConfirm);
        }

        private void LoadQR()
        {
            try
            {
                string encodedContent = Uri.EscapeDataString(_content);
                string url = $"https://img.vietqr.io/image/{BANK_ID}-{ACCOUNT_NO}-print.png?amount={_amount}&addInfo={encodedContent}&accountName={Uri.EscapeDataString(ACCOUNT_NAME)}";
                
                pbQR.LoadAsync(url);
                lblStatus.Text = "Scan with your Banking App";

                if (_customerScreen != null && !_customerScreen.IsDisposed)
                {
                    _customerScreen.ShowQR(url);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error loading QR";
                MessageBox.Show("Could not load QR Code: " + ex.Message);
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Have you completed the payment on your banking app?", 
                "Confirm Payment", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (_customerScreen != null && !_customerScreen.IsDisposed) _customerScreen.HideQR();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
