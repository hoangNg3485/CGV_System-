using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Model1;

namespace DAL
{
    public class ThanhVienDAL
    {
        private CGVModel db = new CGVModel();

        public ThanhVien GetThanhVien(string maTV)
        {
            return db.ThanhViens.Find(maTV);
        }

        public bool UpdateDiemTichLuy(string maTV, int diemMoi)
        {
            var tv = db.ThanhViens.Find(maTV);
            if (tv != null)
            {
                tv.DiemTichLuy = diemMoi;
                db.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
