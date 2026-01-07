namespace GUI
{
    partial class frmMember
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnDiscountCoupon = new System.Windows.Forms.Button(); 
            this.btnUsePoints = new System.Windows.Forms.Button();
            this.btnAccumulate = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.lblTitle.Text = "Member Search";
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            this.txtMemberID.Location = new System.Drawing.Point(20, 50);
            this.txtMemberID.Size = new System.Drawing.Size(200, 25);
            this.txtMemberID.Text = "TV001";
            this.txtMemberID.BackColor = System.Drawing.Color.FromArgb(64,64,64);
            this.txtMemberID.ForeColor = System.Drawing.Color.White;
            this.txtMemberID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.btnSearch.Text = "Search";
            this.btnSearch.Location = new System.Drawing.Point(230, 48);
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Size = new System.Drawing.Size(80, 27);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.lblInfo.Location = new System.Drawing.Point(20, 90);
            this.lblInfo.Size = new System.Drawing.Size(350, 60);
            this.lblInfo.Text = "Info will appear here...";
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.btnDiscountCoupon.Text = "Coupon (-50k)";
            this.btnDiscountCoupon.Location = new System.Drawing.Point(20, 160);
            this.btnDiscountCoupon.Size = new System.Drawing.Size(120, 35);
            this.btnDiscountCoupon.Click += new System.EventHandler(this.btnDiscountCoupon_Click);
            this.btnDiscountCoupon.Enabled = false;
            this.btnDiscountCoupon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiscountCoupon.BackColor = System.Drawing.Color.FromArgb(60,60,60);
            this.btnDiscountCoupon.ForeColor = System.Drawing.Color.White;
            this.btnDiscountCoupon.FlatAppearance.BorderSize = 0;

            this.btnUsePoints.Text = "Use Points";
            this.btnUsePoints.Location = new System.Drawing.Point(150, 160);
            this.btnUsePoints.Size = new System.Drawing.Size(120, 35);
            this.btnUsePoints.Click += new System.EventHandler(this.btnUsePoints_Click);
            this.btnUsePoints.Enabled = false;
            this.btnUsePoints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsePoints.BackColor = System.Drawing.Color.FromArgb(60,60,60);
            this.btnUsePoints.ForeColor = System.Drawing.Color.White;
            this.btnUsePoints.FlatAppearance.BorderSize = 0;

            this.btnAccumulate.Text = "Tích điểm";
            this.btnAccumulate.Location = new System.Drawing.Point(20, 205); 
            this.btnAccumulate.Size = new System.Drawing.Size(120, 35);
            this.btnAccumulate.Click += new System.EventHandler(this.btnAccumulate_Click);
            this.btnAccumulate.Enabled = false;
            this.btnAccumulate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccumulate.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnAccumulate.ForeColor = System.Drawing.Color.White;
            this.btnAccumulate.FlatAppearance.BorderSize = 0;

            this.btnClose.Text = "Close";
            this.btnClose.Location = new System.Drawing.Point(280, 160);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Size = new System.Drawing.Size(80, 35);

            this.ClientSize = new System.Drawing.Size(400, 260); 
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtMemberID);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnDiscountCoupon);
            this.Controls.Add(this.btnUsePoints);
            this.Controls.Add(this.btnAccumulate); 
            this.Controls.Add(this.btnClose);
            this.Name = "frmMember";
            this.Text = "Member Logic";
            this.BackColor = System.Drawing.Color.FromArgb(32,32,32);
            this.ForeColor = System.Drawing.Color.White;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtMemberID;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnDiscountCoupon;
        private System.Windows.Forms.Button btnUsePoints;
        private System.Windows.Forms.Button btnAccumulate;
        private System.Windows.Forms.Button btnClose;
    }
}
