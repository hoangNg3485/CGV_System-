using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Model1;

namespace DAL
{
    public class NhanVienDAL
    {
        private CGVModel db = new CGVModel();

        public NhanVien GetNhanVien(string username, string password)
        {
            return db.NhanViens.FirstOrDefault(nv => nv.UserName == username && nv.Password == password);
        }
    }
}
