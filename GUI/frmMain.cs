using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DAL.Model1;

namespace GUI
{
    public partial class frmMain : Form
    {
        private NhanVien _currentUser;
        private ThanhVien _currentMember = null;
        private frmCustomerView _customerScreen; 
        private SanPhamBUS spBUS = new SanPhamBUS();
        private ThanhVienBUS tvBUS = new ThanhVienBUS();
        private List<ChiTietHoaDon> cart = new List<ChiTietHoaDon>();

        public frmMain(NhanVien user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            SetupTheme();
            SetupDataGridView();
            LoadProducts();
            
            _customerScreen = new frmCustomerView();
            _customerScreen.Show();
            _customerScreen.ShowIdle();
        }

        private void SetupTheme()
        {
            Color darkBg = Color.FromArgb(32, 32, 32); 
            
            this.BackColor = darkBg;
            flpSanPham.BackColor = darkBg;
            pnlLeft.BackColor = darkBg; 
            pnlBottom.BackColor = darkBg; 

            pnlRight.BackColor = Color.FromArgb(45, 45, 45); 
            pnlTotal.BackColor = Color.FromArgb(45, 45, 45);

            lblTotal.ForeColor = Color.Yellow;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSubTotal.ForeColor = Color.Silver;
            lblDiscount.ForeColor = Color.FromArgb(46, 204, 113); 

            SetupBottomButtons();

            StyleSmallButton(btnDeleteOne);
            StyleSmallButton(btnDeleteAll);
            btnDeleteAll.ForeColor = Color.Red;
        }

        private void SetupBottomButtons()
        {
            List<Button> allButtons = new List<Button>();
            
            foreach (Control c in tlpFunc.Controls) if (c is Button b) allButtons.Add(b);
            foreach (Control c in tlpPay.Controls) if (c is Button b) allButtons.Add(b);
            foreach (Control c in pnlCloseGroup.Controls) if (c is Button b) allButtons.Add(b);

            foreach (Button btn in allButtons)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                if (btn.Text.ToUpper().Contains("CASH") || btn.Text.ToUpper().Contains("CARD") 
                    || btn.Text.ToUpper().Contains("QR") || btn.Text.ToUpper().Contains("GIFT"))
                {
                    btn.BackColor = Color.FromArgb(192, 57, 43); 
                    btn.Height = 60; 
                }
                else if (btn.Text.ToUpper().Contains("CLOSING"))
                {
                    btn.BackColor = Color.FromArgb(100, 30, 22); 
                }
                else
                {
                    btn.BackColor = Color.FromArgb(64, 64, 64); 
                    btn.Height = 45; 
                }
                
                btn.Dock = DockStyle.Fill; 
            }
        }


        private void StyleSmallButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.Gray;
            btn.BackColor = Color.FromArgb(45, 45, 45);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9F);
        }

        private void SetupDataGridView()
        {
            dgvCart.BackgroundColor = Color.FromArgb(45, 45, 45); 
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCart.GridColor = Color.FromArgb(70, 70, 70);
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.RowHeadersVisible = false;

            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gold; 
            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvCart.ColumnHeadersHeight = 40;
            dgvCart.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgvCart.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvCart.DefaultCellStyle.ForeColor = Color.White;
            dgvCart.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold); 
            dgvCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 70);
            dgvCart.DefaultCellStyle.SelectionForeColor = Color.Gold;
            
            dgvCart.RowTemplate.Height = 40; 
        }

        private void LoadProducts()
        {
            flpSanPham.Controls.Clear();
            var products = spBUS.GetAllProducts();

            int totalW = flpSanPham.Width - 60; 
            int gap = 15; 
            int colWidth = (totalW - (gap * 4)) / 5; 

            FlowLayoutPanel pnlStandard = CreateColumnPanel("Standard Combos", colWidth, Color.Transparent);
            FlowLayoutPanel pnlMovie = CreateColumnPanel("Movie Combos", colWidth, Color.Transparent);
            FlowLayoutPanel pnlPopcorn = CreateColumnPanel("Popcorn", colWidth, Color.Transparent);
            FlowLayoutPanel pnlSnack = CreateColumnPanel("Snacks", colWidth, Color.Transparent);
            FlowLayoutPanel pnlDrink = CreateColumnPanel("Drinks", colWidth, Color.Transparent);

            Padding colMargin = new Padding(0, 0, gap, 0); 

            pnlStandard.Width = colWidth; pnlStandard.Margin = colMargin;
            pnlMovie.Width = colWidth; pnlMovie.Margin = colMargin;
            pnlPopcorn.Width = colWidth; pnlPopcorn.Margin = colMargin;
            pnlSnack.Width = colWidth; pnlSnack.Margin = colMargin;
            
            pnlDrink.Width = colWidth; 
            pnlDrink.Margin = new Padding(0);

            foreach (var p in products)
            {
                Button btn = CreateProductButton(p, colWidth); 
                
                string name = p.TenSP.ToLower();

                if (name.Contains("popcorn") || name.Contains("bắp"))
                {
                    pnlPopcorn.Controls.Add(btn);
                }
                else if (name.Contains("kokokrunch") || name.Contains("lays") || name.Contains("masita") || name.Contains("snack"))
                {
                    pnlSnack.Controls.Add(btn);
                }
                else if (name.Contains("coke") || name.Contains("tea") || name.Contains("water") || name.Contains("dasani") || name.Contains("sprite"))
                {
                    pnlDrink.Controls.Add(btn);
                }
                else if (name.Contains("movie") || name.Contains("snoopy") || name.Contains("wish") || name.Contains("doraemon") || name.Contains("conan") || name.Contains("godzilla"))
                {
                    pnlMovie.Controls.Add(btn); 
                }
                else
                {
                    pnlStandard.Controls.Add(btn);
                }
            }

            int actualContentWidth = (colWidth * 5) + (gap * 4);
            int unusedSpace = flpSanPham.Width - actualContentWidth;
            int sidePadding = unusedSpace / 2;
            if (sidePadding < 20) sidePadding = 20;

            flpSanPham.Padding = new Padding(sidePadding, 10, 0, 10); 
            flpSanPham.Controls.Add(pnlStandard);
            flpSanPham.Controls.Add(pnlMovie);
            flpSanPham.Controls.Add(pnlPopcorn);
            flpSanPham.Controls.Add(pnlSnack);
            flpSanPham.Controls.Add(pnlDrink);
        }

        private FlowLayoutPanel CreateColumnPanel(string title, int w, Color bg)
        {
            FlowLayoutPanel p = new FlowLayoutPanel();
            p.Size = new Size(w, 2000); 
            p.Width = w;
            p.AutoSize = true; 
            p.MaximumSize = new Size(w, 0); 
            p.MinimumSize = new Size(w, 500); 
            p.FlowDirection = FlowDirection.TopDown;
            p.WrapContents = false;
            p.BackColor = bg;
            p.Margin = new Padding(5);
            p.Padding = new Padding(0, 10, 0, 10); 

            Label lbl = new Label();
            lbl.Text = title.ToUpper();
            lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold); 
            lbl.ForeColor = Color.Yellow;
            lbl.AutoSize = false;
            lbl.Width = w; 
            lbl.Height = 40;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            p.Controls.Add(lbl);

            return p;
        }

        private Button CreateProductButton(SanPham p, int width)
        {
            ModernButton btn = new ModernButton(); 
            string price = p.DonGia.ToString("N0");
            btn.Text = $"{p.TenSP}\n{price}";
            btn.Size = new Size(width, 100); 
            btn.Tag = p;
            btn.BorderRadius = 15; 
            btn.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Margin = new Padding(5); 

            Color baseColor;
            string name = p.TenSP.ToLower();
            
            if (p.IsCombo == true)
            {
                if (name.Contains("movie") || name.Contains("avatar") || name.Contains("zootopia"))
                    baseColor = Color.FromArgb(142, 68, 173); 
                else
                    baseColor = Color.FromArgb(230, 126, 34); 
            }
            else if (name.Contains("popcorn") || name.Contains("bắp"))
            {
                baseColor = Color.FromArgb(243, 156, 18); 
            }
            else if (name.Contains("snack") || name.Contains("lays") || name.Contains("seaweed"))
            {
                baseColor = Color.FromArgb(39, 174, 96); 
            }
            else 
            {
                baseColor = Color.FromArgb(41, 128, 185); 
            }

            btn.BackColor = baseColor;
            btn.ForeColor = Color.White;
            
            btn.MouseEnter += (s, ev) => { btn.BackColor = ControlPaint.Light(baseColor); };
            btn.MouseLeave += (s, ev) => { btn.BackColor = baseColor; };

            btn.Click += Product_Click;
            return btn;
        }

        private decimal globalDiscount = 0;
        private OrderBUS orderBUS = new OrderBUS();

        private async void Product_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            
            btn.Padding = new Padding(5); 
            await System.Threading.Tasks.Task.Delay(100);
            btn.Padding = new Padding(0);

            SanPham sp = btn.Tag as SanPham;

            if (sp.IsCombo == true || sp.TenSP.ToLower().Contains("popcorn"))
            {
                frmSelectMenu frm = new frmSelectMenu(sp);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    AddToCart(sp, frm.ExtraPrice, frm.SelectedNote);
                }
            }
            else
            {
                AddToCart(sp, 0, "");
            }
        }

        private void AddToCart(SanPham sp, decimal extraPrice, string note)
        {
            var existing = cart.FirstOrDefault(c => c.MaSP == sp.MaSP && c.GhiChu == note);

            if (existing != null)
            {
                existing.SoLuong++;
            }
            else
            {
                ChiTietHoaDon item = new ChiTietHoaDon();
                item.MaSP = sp.MaSP;
                item.SanPham = sp;
                item.SoLuong = 1;
                item.DonGia = sp.DonGia + extraPrice;
                item.GhiChu = note;
                cart.Add(item);
            }
            UpdateCartGrid();
        }

        private void UpdateCartGrid()
        {
            dgvCart.Rows.Clear();
            decimal total = 0;
            foreach (var item in cart)
            {
                decimal rowTotal = item.SoLuong * item.DonGia;
                total += rowTotal;

                string displayName = item.SanPham.TenSP;
                if (!string.IsNullOrEmpty(item.GhiChu)) displayName += " (" + item.GhiChu + ")";

                dgvCart.Rows.Add(displayName, item.SoLuong, rowTotal.ToString("N0"));
            }

            decimal finalTotal = total - globalDiscount;
            if (finalTotal < 0) finalTotal = 0;

            lblSubTotal.Text = $"Tổng tiền hàng: {total:N0}";
            lblDiscount.Text = $"Giảm giá: {globalDiscount:N0}";
            lblTotal.Text = $"Thanh toán: {finalTotal:N0} VND";

            if (_customerScreen != null && !_customerScreen.IsDisposed)
            {
                if (cart.Count == 0)
                    _customerScreen.ShowIdle();
                else
                    _customerScreen.UpdateCart(cart, total, globalDiscount, finalTotal);
            }
        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            decimal currentTotal = cart.Sum(x => x.SoLuong * x.DonGia);
            frmMember frm = new frmMember(currentTotal);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.IsAccumulatingPoints)
                {
                    _currentMember = frm.CurrentMember; 
                }
                else
                {
                    globalDiscount += frm.DiscountAmount;
                    UpdateCartGrid();
                }
            }
        }

        private void btnCash_Click(object sender, EventArgs e) { ProcessPayment("Cash"); }
        private void btnCard_Click(object sender, EventArgs e) { ProcessPayment("Credit Card"); }
        private void btnQR_Click(object sender, EventArgs e) 
        { 
            if (cart.Count == 0) return;

            decimal total = cart.Sum(x => x.SoLuong * x.DonGia) - globalDiscount;
            if (total < 0) total = 0;

            string content = $"CGV{DateTime.Now:HHmm}"; 
            
            frmQRPayment frm = new frmQRPayment(total, content, _customerScreen);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ProcessPayment("QR Payment (VietQR)"); 
            }
        }

        private void btnDeleteOne_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                int index = dgvCart.SelectedRows[0].Index;
                if (index >= 0 && index < cart.Count)
                {
                    var item = cart[index];
                    if (item.SoLuong > 1)
                    {
                        item.SoLuong--;
                    }
                    else
                    {
                        cart.RemoveAt(index);
                    }
                    UpdateCartGrid();
                }
            }
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            cart.Clear();
            cart.Clear();
            globalDiscount = 0;
            _currentMember = null; 
            UpdateCartGrid();
        }

        private void ProcessPayment(string method)
        {
            if (cart.Count == 0) return;

            decimal total = cart.Sum(x => x.SoLuong * x.DonGia);
            decimal finalTotal = total - globalDiscount;
            if (finalTotal < 0) finalTotal = 0;

            HoaDon hd = new HoaDon();
            hd.NgayLap = DateTime.Now;
            hd.TongTien = total;
            hd.GiamGia = globalDiscount;
            hd.ThanhTien = finalTotal;
            hd.PhuongThucTT = method;
            hd.MaNV = _currentUser.UserName;

            try
            {
                List<ChiTietHoaDon> dbDetails = new List<ChiTietHoaDon>();
                foreach (var item in cart)
                {
                    dbDetails.Add(new ChiTietHoaDon
                    {
                        MaSP = item.MaSP,
                        SoLuong = item.SoLuong,
                        DonGia = item.DonGia,
                        GhiChu = item.GhiChu
                    });
                }

                orderBUS.Checkout(hd, dbDetails);

                MessageBox.Show("Thanh toán thành công! (" + method + ")");
                
                if (_currentMember != null)
                {
                    int pointsEarned = tvBUS.CalculatePointsEarned(finalTotal);
                    if (pointsEarned > 0)
                    {
                        bool added = tvBUS.AddPoints(_currentMember.MaTV, _currentMember.DiemTichLuy ?? 0, pointsEarned);
                        if (added)
                        {
                            MessageBox.Show($"Tích thành công {pointsEarned} điểm cho khách hàng {_currentMember.HoTen}!");
                        }
                    }
                    _currentMember = null; 
                }

                cart.Clear();
                globalDiscount = 0;
                UpdateCartGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message + "\n" + ex.InnerException?.Message);
            }
        }

        private void btnGiftCard_Click(object sender, EventArgs e) 
        {
             string code = frmCustomInput.Show("Enter Gift Card Code:", "Gift Card Payment");
             if (string.IsNullOrEmpty(code)) return;
             
             decimal balance = 500000; 
             MessageBox.Show($"Gift Card Balance: {balance:N0} VND");
             
             decimal currentTotal = cart.Sum(x => x.SoLuong * x.DonGia) - globalDiscount;
             if (currentTotal <= 0) currentTotal = 0;

             if (balance >= currentTotal)
             {
                 ProcessPayment("Gift Card (" + code + ")");
             }
             else
             {
                 MessageBox.Show("Insufficient balance! Please use another method for remaining: " + (currentTotal - balance).ToString("N0"));
             }
        }

        private void btnMovieCalendar_Click(object sender, EventArgs e) 
        { 
             frmMovieCalendar frm = new frmMovieCalendar();
             frm.ShowDialog();
        }

        private void btnCoupon_Click(object sender, EventArgs e) 
        { 
             Form prompt = new Form();
             prompt.Width = 350; prompt.Height = 180;
             prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
             prompt.Text = "Select Coupon";
             prompt.StartPosition = FormStartPosition.CenterParent;
             prompt.BackColor = Color.FromArgb(32, 32, 32);
             
             Label lbl = new Label();
             lbl.Text = "Choose Discount Amount:";
             lbl.ForeColor = Color.White;
             lbl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
             lbl.Location = new Point(20, 20);
             lbl.AutoSize = true;
             prompt.Controls.Add(lbl);

             Button b30 = new Button() { Text = "30%", Left = 30, Width = 120, Top = 70, Height = 50, DialogResult = DialogResult.Yes };
             b30.BackColor = Color.FromArgb(60, 60, 60);
             b30.ForeColor = Color.White;
             b30.FlatStyle = FlatStyle.Flat;
             b30.FlatAppearance.BorderSize = 0;
             b30.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
             b30.Cursor = Cursors.Hand;
             b30.MouseEnter += (s, ev) => b30.BackColor = Color.FromArgb(192, 57, 43); 
             b30.MouseLeave += (s, ev) => b30.BackColor = Color.FromArgb(60, 60, 60);

             Button b50 = new Button() { Text = "50%", Left = 180, Width = 120, Top = 70, Height = 50, DialogResult = DialogResult.No };
             b50.BackColor = Color.FromArgb(60, 60, 60);
             b50.ForeColor = Color.White;
             b50.FlatStyle = FlatStyle.Flat;
             b50.FlatAppearance.BorderSize = 0;
             b50.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
             b50.Cursor = Cursors.Hand;
             b50.MouseEnter += (s, ev) => b50.BackColor = Color.FromArgb(192, 57, 43);
             b50.MouseLeave += (s, ev) => b50.BackColor = Color.FromArgb(60, 60, 60);

             prompt.Controls.Add(b30);
             prompt.Controls.Add(b50);
             
             var result = prompt.ShowDialog();
             
             decimal currentTotal = cart.Sum(x => x.SoLuong * x.DonGia);
             if (result == DialogResult.Yes) 
             {
                 globalDiscount = currentTotal * 0.3m;
                 MessageBox.Show("Applied 30% Discount!");
             }
             else if (result == DialogResult.No) 
             {
                 globalDiscount = currentTotal * 0.5m;
                 MessageBox.Show("Applied 50% Discount!");
             }
             UpdateCartGrid();
        }

        private void btnVoucher_Click(object sender, EventArgs e) 
        { 
             if (cart.Count == 0) { MessageBox.Show("Cart is empty!"); return; }
             
             frmVoucherInput frm = new frmVoucherInput();
             if (frm.ShowDialog() == DialogResult.OK)
             {
                 string code = frm.VoucherCode;
                 string pin = frm.VoucherPIN;

                 bool isValid = orderBUS.ValidateVoucher(code, pin);
                 if (!isValid)
                 {
                     MessageBox.Show("Invalid Voucher Code or PIN.");
                     return;
                 }

                 bool found = false;
                 foreach(var item in cart)
                 {
                     if (item.SanPham.TenSP.ToLower().Contains("cgv combo"))
                     {
                         item.DonGia = 0;
                         found = true;
                         MessageBox.Show("Voucher Applied! CGV Combo is now Free.");
                         break; 
                     }
                 }
                 if (!found) MessageBox.Show("No CGV Combo found in cart to apply voucher.");
                 UpdateCartGrid();
             }
        }

        private void btnExchange_Click(object sender, EventArgs e) 
        { 
            string code = frmCustomInput.Show("Enter Exchange Code (Demo: EX_COMBO1, EX_AVATAR, EX_POPCORN, EX_COKE, EX_SNACK):", "Exchange Coupon");
            if (string.IsNullOrEmpty(code)) return;

            string searchKey = "";
            switch (code.ToUpper())
            {
                case "EX_COMBO1": searchKey = "cgv combo"; break;
                case "EX_AVATAR": searchKey = "avatar"; break;
                case "EX_POPCORN": searchKey = "popcorn 32oz"; break;
                case "EX_COKE": searchKey = "coke"; break;
                case "EX_SNACK": searchKey = "lays seaweed"; break;
                default:
                    MessageBox.Show("Invalid Exchange Code!");
                    return;
            }

            var allProducts = spBUS.GetAllProducts();
            var p = allProducts.FirstOrDefault(x => x.TenSP.ToLower().Contains(searchKey));

            if (p != null)
            {
                bool needsSelection = p.IsCombo == true || p.TenSP.ToLower().Contains("popcorn");

                if (needsSelection)
                {
                    frmSelectMenu frm = new frmSelectMenu(p);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        AddToCart(p, frm.ExtraPrice, frm.SelectedNote + " (Exchange)");
                        
                         var last = cart.LastOrDefault(c => c.MaSP == p.MaSP && c.GhiChu == (frm.SelectedNote + " (Exchange)"));
                         if (last != null)
                         {
                             last.DonGia = frm.ExtraPrice; 
                         }
                         UpdateCartGrid();
                    }
                }
                else
                {
                     AddToCart(p, 0, "Exchange");
                     var last = cart.LastOrDefault(c => c.MaSP == p.MaSP && c.GhiChu == "Exchange");
                     if (last != null) last.DonGia = 0;
                     UpdateCartGrid();
                }
            }
            else
            {
                MessageBox.Show($"Product for code {code} not found in database.");
            }
        }

        private void btnBarcode_Click(object sender, EventArgs e) 
        { 
             string code = frmCustomInput.Show("Scan/Enter GiftCard Code:", "Barcode Check");
             if (!string.IsNullOrEmpty(code))
                MessageBox.Show($"Card {code}\nBalance: 500,000 VND\nExp: 31/12/2025");
        }

        private void btnReceipt_Click(object sender, EventArgs e) 
        { 
             string maHD = frmCustomInput.Show("Enter Invoice ID:", "Receipt Lookup");
             if (string.IsNullOrEmpty(maHD)) return;

             var hd = orderBUS.GetInvoice(maHD);
             if (hd == null)
             {
                 MessageBox.Show("Invoice not found!");
                 return;
             }

             string info = "--- RECEIPT REPRINT ---\n";
             info += $"ID: {hd.MaHD}\n";
             info += $"Date: {hd.NgayLap}\n";
             info += $"Staff: {hd.MaNV}\n";
             info += $"Member: {hd.MaTV ?? "Guest"}\n";
             info += "----------------------\n";
             foreach(var c in hd.ChiTietHoaDons) 
             {
                  string name = c.SanPham != null ? c.SanPham.TenSP : c.MaSP;
                  info += $"- {name} x{c.SoLuong} : {c.SoLuong*c.DonGia:N0}\n";
             }
             info += "----------------------\n";
             info += $"Total: {hd.TongTien:N0}\n";
             info += $"Discount: {hd.GiamGia:N0}\n";
             info += $"Final: {hd.ThanhTien:N0}\n";
             info += $"Method: {hd.PhuongThucTT}\n";

             MessageBox.Show(info, "Receipt View");
        }

        private void btnResavingPoint_Click(object sender, EventArgs e) 
        { 
             string maHD = frmCustomInput.Show("Enter Invoice ID:", "Resaving Point - Step 1/2");
             if (string.IsNullOrEmpty(maHD)) return;

             string maTV = frmCustomInput.Show("Enter Member ID:", "Resaving Point - Step 2/2");
             if (string.IsNullOrEmpty(maTV)) return;

             string result = orderBUS.ResavePoint(maHD, maTV);
             MessageBox.Show(result);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            frmInventory frm = new frmInventory();
            frm.ShowDialog();
        }

        private void btnClosing_Click(object sender, EventArgs e) 
        { 
             var report = orderBUS.GetClosingReport(_currentUser.UserName);
             frmClosingReport frm = new frmClosingReport(report);
             
             if (frm.ShowDialog() == DialogResult.OK)
             {
                 bool success = orderBUS.CloseSession(_currentUser.UserName);
                 if (!success)
                 {
                     MessageBox.Show("Warning: Could not clear session data strictly. Closing anyway.");
                 }
                 Application.Exit();
             }
        }

    }
}