using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DAL.Model1;

namespace BUS
{
    public class OrderBUS
    {
        private HoaDonDAL hoaDonDAL = new HoaDonDAL();
        private GiftCardDAL giftCardDAL = new GiftCardDAL();

        public void Checkout(HoaDon hoaDon, List<ChiTietHoaDon> details)
        {
             hoaDonDAL.CreateHoaDon(hoaDon, details);
        }

        public GiftCard GetGiftCard(string serial)
        {
            return giftCardDAL.GetGiftCard(serial);
        }

        public bool ProcessGiftCardPayment(string serial, decimal amount)
        {
            return giftCardDAL.UpdateBalance(serial, amount);
        }
        private ThanhVienBUS tvBUS = new ThanhVienBUS();

        public HoaDon GetInvoice(string maHD)
        {
            return hoaDonDAL.GetHoaDon(maHD);
        }

        public string ResavePoint(string maHD, string maTV)
        {
            HoaDon hd = hoaDonDAL.GetHoaDon(maHD);
            if (hd == null) return "Unknown Invoice ID";
            
            if (!string.IsNullOrEmpty(hd.MaTV)) return "Invoice already accumulated points for member " + hd.MaTV;

            ThanhVien tv = tvBUS.GetMember(maTV);
            if (tv == null) return "Member ID not found";

            int points = (int)(hd.TongTien * 0.05m); 
            
            bool ok = tvBUS.AddPoints(maTV, (int)tv.DiemTichLuy, points);
            if (ok)
            {
                hoaDonDAL.UpdateMember(maHD, maTV);
                return $"Success! Added {points} points to {tv.HoTen}.";
            }
            return "Failed to update points.";
        }

        public bool ValidateVoucher(string code, string pin)
        {
            var vouchers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
                { "CODE1", "123456" },
                { "CODE2", "111111" },
                { "CODE3", "222222" },
                { "CGV01", "654321" },
                { "DEMO5", "999999" }
            };

            if (vouchers.ContainsKey(code) && vouchers[code] == pin)
            {
                return true;
            }
            return false;
        }
        public ClosingReportDTO GetClosingReport(string maNV)
        {
            var invoices = hoaDonDAL.GetInvoicesByDateAndUser(DateTime.Now, maNV);
            
            ClosingReportDTO report = new ClosingReportDTO();
            report.StaffName = maNV; 
            report.ReportDate = DateTime.Now;
            report.TotalInvoices = invoices.Count;
            report.TotalRevenue = invoices.Sum(i => i.ThanhTien);
            
            report.PaymentSummary = invoices
                .GroupBy(i => i.PhuongThucTT)
                .Select(g => new PaymentMethodSummary 
                { 
                    Method = g.Key, 
                    Amount = g.Sum(x => x.ThanhTien),
                    Count = g.Count()
                })
                .ToList();

            return report;
        }

        public bool CloseSession(string maNV)
        {
            return hoaDonDAL.DeleteInvoicesByDateAndUser(DateTime.Now, maNV);
        }
    }

    public class ClosingReportDTO
    {
        public string StaffName { get; set; }
        public DateTime ReportDate { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<PaymentMethodSummary> PaymentSummary { get; set; }
    }

    public class PaymentMethodSummary
    {
        public string Method { get; set; }
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }
}
