
namespace GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.flpSanPham = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblSubTotal = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnDeleteOne = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlPayGroup = new System.Windows.Forms.Panel();
            this.tlpPay = new System.Windows.Forms.TableLayoutPanel();
            this.btnQR = new GUI.ModernButton();
            this.btnGiftCard = new GUI.ModernButton();
            this.btnCash = new GUI.ModernButton();
            this.btnCard = new GUI.ModernButton();
            this.pnlCloseGroup = new System.Windows.Forms.Panel();
            this.btnClosing = new GUI.ModernButton();
            this.pnlFuncGroup = new System.Windows.Forms.Panel();
            this.tlpFunc = new System.Windows.Forms.TableLayoutPanel();
            this.btnMember = new GUI.ModernButton();
            this.btnMovieCalendar = new GUI.ModernButton();
            this.btnCoupon = new GUI.ModernButton();
            this.btnVoucher = new GUI.ModernButton();
            this.btnExchange = new GUI.ModernButton();
            this.btnBarcode = new GUI.ModernButton();
            this.btnReceipt = new GUI.ModernButton();
            this.btnReceipt = new GUI.ModernButton();
            this.btnResavingPoint = new GUI.ModernButton();
            this.btnInventory = new GUI.ModernButton();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlTotal.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlPayGroup.SuspendLayout();
            this.tlpPay.SuspendLayout();
            this.pnlCloseGroup.SuspendLayout();
            this.pnlFuncGroup.SuspendLayout();
            this.tlpFunc.SuspendLayout();
            this.SuspendLayout();
            
            this.pnlLeft.Controls.Add(this.flpSanPham);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(907, 407);
            this.pnlLeft.TabIndex = 0;
            
            this.flpSanPham.AutoScroll = true;
            this.flpSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSanPham.Location = new System.Drawing.Point(0, 0);
            this.flpSanPham.Name = "flpSanPham";
            this.flpSanPham.Padding = new System.Windows.Forms.Padding(7);
            this.flpSanPham.Size = new System.Drawing.Size(907, 407);
            this.flpSanPham.TabIndex = 0;
            
            this.pnlRight.Controls.Add(this.dgvCart);
            this.pnlRight.Controls.Add(this.pnlTotal);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(907, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(300, 407);
            this.pnlRight.TabIndex = 1;
            
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colQty,
            this.colPrice});
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.Location = new System.Drawing.Point(0, 0);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(300, 251);
            this.dgvCart.TabIndex = 0;
            
            this.colName.HeaderText = "Item Name";
            this.colName.Name = "colName";
            this.colName.Width = 150;
            
            this.colQty.HeaderText = "Qty";
            this.colQty.Name = "colQty";
            this.colQty.Width = 50;
            
            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            
            this.pnlTotal.BackColor = System.Drawing.Color.LightGray;
            this.pnlTotal.Controls.Add(this.lblSubTotal);
            this.pnlTotal.Controls.Add(this.lblDiscount);
            this.pnlTotal.Controls.Add(this.lblTotal);
            this.pnlTotal.Controls.Add(this.btnDeleteOne);
            this.pnlTotal.Controls.Add(this.btnDeleteAll);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotal.Location = new System.Drawing.Point(0, 251);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Padding = new System.Windows.Forms.Padding(9);
            this.pnlTotal.Size = new System.Drawing.Size(300, 156);
            this.pnlTotal.TabIndex = 1;
            
            this.lblSubTotal.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubTotal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubTotal.ForeColor = System.Drawing.Color.White;
            this.lblSubTotal.Location = new System.Drawing.Point(9, 78);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new System.Drawing.Size(282, 26);
            this.lblSubTotal.TabIndex = 0;
            this.lblSubTotal.Text = "Tổng tiền hàng: 0";
            this.lblSubTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            this.lblDiscount.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiscount.ForeColor = System.Drawing.Color.LightGreen;
            this.lblDiscount.Location = new System.Drawing.Point(9, 52);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(282, 26);
            this.lblDiscount.TabIndex = 1;
            this.lblDiscount.Text = "Giảm giá: 0";
            this.lblDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.Yellow;
            this.lblTotal.Location = new System.Drawing.Point(9, 9);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(282, 43);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Thanh toán: 0 VND";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            this.btnDeleteOne.BackColor = System.Drawing.Color.White;
            this.btnDeleteOne.Location = new System.Drawing.Point(9, 113);
            this.btnDeleteOne.Name = "btnDeleteOne";
            this.btnDeleteOne.Size = new System.Drawing.Size(137, 35);
            this.btnDeleteOne.TabIndex = 3;
            this.btnDeleteOne.Text = "Delete Item";
            this.btnDeleteOne.UseVisualStyleBackColor = false;
            this.btnDeleteOne.Click += new System.EventHandler(this.btnDeleteOne_Click);
            
            this.btnDeleteAll.BackColor = System.Drawing.Color.White;
            this.btnDeleteAll.Location = new System.Drawing.Point(154, 113);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(137, 35);
            this.btnDeleteAll.TabIndex = 4;
            this.btnDeleteAll.Text = "Delete All";
            this.btnDeleteAll.UseVisualStyleBackColor = false;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.pnlBottom.Controls.Add(this.pnlPayGroup);
            this.pnlBottom.Controls.Add(this.pnlCloseGroup);
            this.pnlBottom.Controls.Add(this.pnlFuncGroup);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 407);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1207, 200);
            this.pnlBottom.TabIndex = 2;
            
            this.pnlPayGroup.Controls.Add(this.tlpPay);
            this.pnlPayGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPayGroup.Location = new System.Drawing.Point(686, 0);
            this.pnlPayGroup.Name = "pnlPayGroup";
            this.pnlPayGroup.Padding = new System.Windows.Forms.Padding(60, 15, 60, 15);
            this.pnlPayGroup.Size = new System.Drawing.Size(392, 200);
            this.pnlPayGroup.TabIndex = 0;
            
            this.tlpPay.ColumnCount = 2;
            this.tlpPay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPay.Controls.Add(this.btnQR, 0, 0);
            this.tlpPay.Controls.Add(this.btnGiftCard, 1, 0);
            this.tlpPay.Controls.Add(this.btnCash, 0, 1);
            this.tlpPay.Controls.Add(this.btnCard, 1, 1);
            this.tlpPay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPay.Location = new System.Drawing.Point(60, 15);
            this.tlpPay.Name = "tlpPay";
            this.tlpPay.RowCount = 2;
            this.tlpPay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPay.Size = new System.Drawing.Size(272, 170);
            this.tlpPay.TabIndex = 0;
            
            this.btnQR.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnQR.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnQR.BorderRadius = 15;
            this.btnQR.BorderSize = 0;
            this.btnQR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQR.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnQR.ForeColor = System.Drawing.Color.White;
            this.btnQR.Location = new System.Drawing.Point(3, 3);
            this.btnQR.Name = "btnQR";
            this.btnQR.Size = new System.Drawing.Size(130, 79);
            this.btnQR.TabIndex = 0;
            this.btnQR.Text = "QR PAYMENT";
            this.btnQR.UseVisualStyleBackColor = false;
            this.btnQR.Click += new System.EventHandler(this.btnQR_Click);
            
            this.btnGiftCard.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnGiftCard.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnGiftCard.BorderRadius = 15;
            this.btnGiftCard.BorderSize = 0;
            this.btnGiftCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGiftCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiftCard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGiftCard.ForeColor = System.Drawing.Color.White;
            this.btnGiftCard.Location = new System.Drawing.Point(139, 3);
            this.btnGiftCard.Name = "btnGiftCard";
            this.btnGiftCard.Size = new System.Drawing.Size(130, 79);
            this.btnGiftCard.TabIndex = 1;
            this.btnGiftCard.Text = "GIFT CARD";
            this.btnGiftCard.UseVisualStyleBackColor = false;
            this.btnGiftCard.Click += new System.EventHandler(this.btnGiftCard_Click);
            
            this.btnCash.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnCash.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCash.BorderRadius = 15;
            this.btnCash.BorderSize = 0;
            this.btnCash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCash.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCash.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCash.ForeColor = System.Drawing.Color.White;
            this.btnCash.Location = new System.Drawing.Point(3, 88);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(130, 79);
            this.btnCash.TabIndex = 2;
            this.btnCash.Text = "CASH";
            this.btnCash.UseVisualStyleBackColor = false;
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);
            
            this.btnCard.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnCard.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCard.BorderRadius = 15;
            this.btnCard.BorderSize = 0;
            this.btnCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCard.ForeColor = System.Drawing.Color.White;
            this.btnCard.Location = new System.Drawing.Point(139, 88);
            this.btnCard.Name = "btnCard";
            this.btnCard.Size = new System.Drawing.Size(130, 79);
            this.btnCard.TabIndex = 3;
            this.btnCard.Text = "CREDIT CARD";
            this.btnCard.UseVisualStyleBackColor = false;
            this.btnCard.Click += new System.EventHandler(this.btnCard_Click);
            
            this.pnlCloseGroup.Controls.Add(this.btnClosing);
            this.pnlCloseGroup.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCloseGroup.Location = new System.Drawing.Point(1078, 0);
            this.pnlCloseGroup.Name = "pnlCloseGroup";
            this.pnlCloseGroup.Padding = new System.Windows.Forms.Padding(9);
            this.pnlCloseGroup.Size = new System.Drawing.Size(129, 200);
            this.pnlCloseGroup.TabIndex = 1;
            
            this.btnClosing.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnClosing.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnClosing.BorderRadius = 15;
            this.btnClosing.BorderSize = 0;
            this.btnClosing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClosing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClosing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClosing.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClosing.ForeColor = System.Drawing.Color.White;
            this.btnClosing.Location = new System.Drawing.Point(9, 9);
            this.btnClosing.Name = "btnClosing";
            this.btnClosing.Size = new System.Drawing.Size(111, 182);
            this.btnClosing.TabIndex = 0;
            this.btnClosing.Text = "CLOSING";
            this.btnClosing.UseVisualStyleBackColor = false;
            this.btnClosing.Click += new System.EventHandler(this.btnClosing_Click);
            
            this.pnlFuncGroup.Controls.Add(this.tlpFunc);
            this.pnlFuncGroup.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFuncGroup.Location = new System.Drawing.Point(0, 0);
            this.pnlFuncGroup.Name = "pnlFuncGroup";
            this.pnlFuncGroup.Padding = new System.Windows.Forms.Padding(4);
            this.pnlFuncGroup.Size = new System.Drawing.Size(850, 200);
            this.pnlFuncGroup.TabIndex = 2;
            
            this.tlpFunc.ColumnCount = 5;
            this.tlpFunc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFunc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFunc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFunc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFunc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFunc.Controls.Add(this.btnMember, 0, 0);
            this.tlpFunc.Controls.Add(this.btnMovieCalendar, 1, 0);
            this.tlpFunc.Controls.Add(this.btnCoupon, 2, 0);
            this.tlpFunc.Controls.Add(this.btnVoucher, 3, 0);
            this.tlpFunc.Controls.Add(this.btnInventory, 4, 0);
            this.tlpFunc.Controls.Add(this.btnExchange, 0, 1);
            this.tlpFunc.Controls.Add(this.btnBarcode, 1, 1);
            this.tlpFunc.Controls.Add(this.btnReceipt, 2, 1);
            this.tlpFunc.Controls.Add(this.btnResavingPoint, 3, 1);
            this.tlpFunc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFunc.Location = new System.Drawing.Point(4, 4);
            this.tlpFunc.Name = "tlpFunc";
            this.tlpFunc.RowCount = 2;
            this.tlpFunc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFunc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFunc.Size = new System.Drawing.Size(678, 192);
            this.tlpFunc.TabIndex = 0;
            
            this.btnMember.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnMember.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnMember.BorderRadius = 15;
            this.btnMember.BorderSize = 0;
            this.btnMember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMember.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMember.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMember.ForeColor = System.Drawing.Color.White;
            this.btnMember.Location = new System.Drawing.Point(3, 3);
            this.btnMember.Name = "btnMember";
            this.btnMember.Size = new System.Drawing.Size(163, 90);
            this.btnMember.TabIndex = 0;
            this.btnMember.Text = "Member";
            this.btnMember.UseVisualStyleBackColor = false;
            this.btnMember.Click += new System.EventHandler(this.btnMember_Click);
            
            this.btnMovieCalendar.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnMovieCalendar.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnMovieCalendar.BorderRadius = 15;
            this.btnMovieCalendar.BorderSize = 0;
            this.btnMovieCalendar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMovieCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMovieCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovieCalendar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMovieCalendar.ForeColor = System.Drawing.Color.White;
            this.btnMovieCalendar.Location = new System.Drawing.Point(172, 3);
            this.btnMovieCalendar.Name = "btnMovieCalendar";
            this.btnMovieCalendar.Size = new System.Drawing.Size(163, 90);
            this.btnMovieCalendar.TabIndex = 1;
            this.btnMovieCalendar.Text = "Movie Calendar";
            this.btnMovieCalendar.UseVisualStyleBackColor = false;
            this.btnMovieCalendar.Click += new System.EventHandler(this.btnMovieCalendar_Click);
            
            this.btnCoupon.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnCoupon.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCoupon.BorderRadius = 15;
            this.btnCoupon.BorderSize = 0;
            this.btnCoupon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCoupon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCoupon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCoupon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCoupon.ForeColor = System.Drawing.Color.White;
            this.btnCoupon.Location = new System.Drawing.Point(341, 3);
            this.btnCoupon.Name = "btnCoupon";
            this.btnCoupon.Size = new System.Drawing.Size(163, 90);
            this.btnCoupon.TabIndex = 2;
            this.btnCoupon.Text = "Coupon";
            this.btnCoupon.UseVisualStyleBackColor = false;
            this.btnCoupon.Click += new System.EventHandler(this.btnCoupon_Click);
            
            this.btnVoucher.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnVoucher.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnVoucher.BorderRadius = 15;
            this.btnVoucher.BorderSize = 0;
            this.btnVoucher.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVoucher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVoucher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoucher.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVoucher.ForeColor = System.Drawing.Color.White;
            this.btnVoucher.Location = new System.Drawing.Point(510, 3);
            this.btnVoucher.Name = "btnVoucher";
            this.btnVoucher.Size = new System.Drawing.Size(165, 90);
            this.btnVoucher.TabIndex = 3;
            this.btnVoucher.Text = "Voucher";
            this.btnVoucher.UseVisualStyleBackColor = false;
            this.btnVoucher.Click += new System.EventHandler(this.btnVoucher_Click);
            
            this.btnExchange.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnExchange.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnExchange.BorderRadius = 15;
            this.btnExchange.BorderSize = 0;
            this.btnExchange.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExchange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExchange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExchange.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExchange.ForeColor = System.Drawing.Color.White;
            this.btnExchange.Location = new System.Drawing.Point(3, 99);
            this.btnExchange.Name = "btnExchange";
            this.btnExchange.Size = new System.Drawing.Size(163, 90);
            this.btnExchange.TabIndex = 4;
            this.btnExchange.Text = "Exchange";
            this.btnExchange.UseVisualStyleBackColor = false;
            this.btnExchange.Click += new System.EventHandler(this.btnExchange_Click);
            
            this.btnBarcode.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnBarcode.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnBarcode.BorderRadius = 15;
            this.btnBarcode.BorderSize = 0;
            this.btnBarcode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBarcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBarcode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBarcode.ForeColor = System.Drawing.Color.White;
            this.btnBarcode.Location = new System.Drawing.Point(172, 99);
            this.btnBarcode.Name = "btnBarcode";
            this.btnBarcode.Size = new System.Drawing.Size(163, 90);
            this.btnBarcode.TabIndex = 5;
            this.btnBarcode.Text = "Barcode";
            this.btnBarcode.UseVisualStyleBackColor = false;
            this.btnBarcode.Click += new System.EventHandler(this.btnBarcode_Click);
            
            this.btnReceipt.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnReceipt.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnReceipt.BorderRadius = 15;
            this.btnReceipt.BorderSize = 0;
            this.btnReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReceipt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceipt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReceipt.ForeColor = System.Drawing.Color.White;
            this.btnReceipt.Location = new System.Drawing.Point(341, 99);
            this.btnReceipt.Name = "btnReceipt";
            this.btnReceipt.Size = new System.Drawing.Size(163, 90);
            this.btnReceipt.TabIndex = 6;
            this.btnReceipt.Text = "Receipt";
            this.btnReceipt.UseVisualStyleBackColor = false;
            this.btnReceipt.Click += new System.EventHandler(this.btnReceipt_Click);
            
            this.btnResavingPoint.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnResavingPoint.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnResavingPoint.BorderRadius = 15;
            this.btnResavingPoint.BorderSize = 0;
            this.btnResavingPoint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResavingPoint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResavingPoint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResavingPoint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResavingPoint.ForeColor = System.Drawing.Color.White;
            this.btnResavingPoint.Location = new System.Drawing.Point(510, 99);
            this.btnResavingPoint.Name = "btnResavingPoint";
            this.btnResavingPoint.Size = new System.Drawing.Size(165, 90);
            this.btnResavingPoint.TabIndex = 7;
            this.btnResavingPoint.Text = "Resaving Point";
            this.btnResavingPoint.UseVisualStyleBackColor = false;
            this.btnResavingPoint.Click += new System.EventHandler(this.btnResavingPoint_Click);
            
            this.btnInventory.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnInventory.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnInventory.BorderRadius = 15;
            this.btnInventory.BorderSize = 0;
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInventory.ForeColor = System.Drawing.Color.White;
            this.btnInventory.Location = new System.Drawing.Point(510, 99);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(165, 90);
            this.btnInventory.TabIndex = 8;
            this.btnInventory.Text = "Inventory";
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1207, 607);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBottom);
            this.Name = "frmMain";
            this.Text = "CGV POS System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlTotal.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlPayGroup.ResumeLayout(false);
            this.tlpPay.ResumeLayout(false);
            this.pnlCloseGroup.ResumeLayout(false);
            this.pnlFuncGroup.ResumeLayout(false);
            this.tlpFunc.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.FlowLayoutPanel flpSanPham;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Button btnDeleteOne;
        private System.Windows.Forms.Button btnDeleteAll;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlPayGroup;
        private System.Windows.Forms.TableLayoutPanel tlpPay;
        private System.Windows.Forms.Panel pnlFuncGroup;
        private System.Windows.Forms.TableLayoutPanel tlpFunc;
        private System.Windows.Forms.Panel pnlCloseGroup;
        
        private GUI.ModernButton btnMember;
        private GUI.ModernButton btnMovieCalendar;
        private GUI.ModernButton btnCoupon;
        private GUI.ModernButton btnVoucher;
        
        private GUI.ModernButton btnExchange;
        private GUI.ModernButton btnBarcode;
        private GUI.ModernButton btnReceipt;
        private GUI.ModernButton btnResavingPoint;
        private GUI.ModernButton btnInventory;
        
        private GUI.ModernButton btnQR;
        private GUI.ModernButton btnGiftCard;
        private GUI.ModernButton btnCash;
        private GUI.ModernButton btnCard;

        private GUI.ModernButton btnClosing;
    }
}
