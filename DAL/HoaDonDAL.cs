using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Model1;

namespace DAL
{
    public class HoaDonDAL
    {
        private CGVModel db = new CGVModel();

        public string CreateHoaDon(HoaDon hoaDon, List<ChiTietHoaDon> listChiTiet)
        {
            try
            {
                if (string.IsNullOrEmpty(hoaDon.MaHD))
                {
                    hoaDon.MaHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
                }

                db.HoaDons.Add(hoaDon);
                
                foreach (var item in listChiTiet)
                {
                    item.MaHD = hoaDon.MaHD;
                    db.ChiTietHoaDons.Add(item);
                }

                db.SaveChanges();
                return hoaDon.MaHD;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public HoaDon GetHoaDon(string maHD)
        {
            return db.HoaDons.Include("ChiTietHoaDons").Include("ChiTietHoaDons.SanPham").FirstOrDefault(h => h.MaHD == maHD);
        }

        public bool UpdateMember(string maHD, string maTV)
        {
            var hd = db.HoaDons.Find(maHD);
            if (hd != null)
            {
                hd.MaTV = maTV;
                db.SaveChanges();
                return true;
            }
            return false;
        }
        public List<HoaDon> GetInvoicesByDateAndUser(DateTime date, string maNV)
        {
            var start = date.Date;
            var end = start.AddDays(1);
            
            return db.HoaDons
                     .Include("ChiTietHoaDons")
                     .Where(h => h.NgayLap >= start && h.NgayLap < end && h.MaNV == maNV)
                     .ToList();
        }
        public bool DeleteInvoicesByDateAndUser(DateTime date, string maNV)
        {
            try
            {
                var invoices = GetInvoicesByDateAndUser(date, maNV);
                if (invoices.Count == 0) return true;

                foreach(var hd in invoices)
                {
                    db.ChiTietHoaDons.RemoveRange(hd.ChiTietHoaDons);
                }
                
                db.HoaDons.RemoveRange(invoices);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
