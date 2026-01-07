using System;
using System.Windows.Forms;
using BUS;
using DAL.Model1;

namespace GUI
{
    public partial class frmMember : Form
    {
        public ThanhVien CurrentMember { get; private set; }
        public decimal DiscountAmount { get; private set; }
        public bool IsAccumulatingPoints { get; private set; }
        
        private ThanhVienBUS bus = new ThanhVienBUS();
        private decimal _currentOrderTotal;

        public frmMember(decimal orderTotal)
        {
            InitializeComponent();
            _currentOrderTotal = orderTotal;
            ApplyButtonStyles();
        }

        private void ApplyButtonStyles()
        {
            StyleButton(btnSearch, System.Drawing.Color.FromArgb(192, 57, 43));
            StyleButton(btnClose, System.Drawing.Color.Gray);
            StyleButton(btnDiscountCoupon, System.Drawing.Color.FromArgb(60, 60, 60));
            StyleButton(btnUsePoints, System.Drawing.Color.FromArgb(60, 60, 60));
            StyleButton(btnAccumulate, System.Drawing.Color.FromArgb(60, 60, 60));
        }

        private void StyleButton(Button btn, System.Drawing.Color backColor)
        {
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => { if(btn.Enabled) btn.BackColor = ControlPaint.Light(backColor); };
            btn.MouseLeave += (s, e) => { if(btn.Enabled) btn.BackColor = backColor; };
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtMemberID.Text;
            var tv = bus.GetMember(id);
            if (tv != null)
            {
                CurrentMember = tv;
                lblInfo.Text = "Name: " + tv.HoTen + "\nPoints: " + tv.DiemTichLuy;
                btnDiscountCoupon.Enabled = true;
                btnUsePoints.Enabled = tv.DiemTichLuy > 0;
                btnAccumulate.Enabled = true;
            }
            else
            {
                lblInfo.Text = "Member not found!";
                btnDiscountCoupon.Enabled = false;
                btnUsePoints.Enabled = false;
                btnAccumulate.Enabled = false;
            }
        }

        private void btnDiscountCoupon_Click(object sender, EventArgs e)
        {
            DiscountAmount = 50000;
            MessageBox.Show("Applied 50k Discount!");
            this.DialogResult = DialogResult.OK; 
            this.Close();
        }

        private void btnUsePoints_Click(object sender, EventArgs e)
        {
            int maxPoints = (int)CurrentMember.DiemTichLuy;
            int maxDeduct = maxPoints * 1000;
            
            DiscountAmount = maxDeduct;
            MessageBox.Show($"Applied {maxDeduct:N0} VND discount from Points!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAccumulate_Click(object sender, EventArgs e)
        {
            IsAccumulatingPoints = true;
            MessageBox.Show($"Member {CurrentMember.HoTen} selected for point accumulation!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
