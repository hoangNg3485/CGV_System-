using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Model1;

namespace DAL
{
    public class SanPhamDAL
    {
        private CGVModel db = new CGVModel();

        public List<SanPham> GetAllSanPhams()
        {
            return db.SanPhams.ToList();
        }

        public SanPham GetSanPhamByID(string maSP)
        {
            return db.SanPhams.Find(maSP);
        }
    }
}
