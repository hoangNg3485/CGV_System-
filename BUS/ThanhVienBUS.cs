using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DAL.Model1;

namespace BUS
{
    public class ThanhVienBUS
    {
        private ThanhVienDAL dal = new ThanhVienDAL();

        public ThanhVien GetMember(string id)
        {
            return dal.GetThanhVien(id);
        }

        public int CalculatePointsEarned(decimal totalAmount)
        {
            return (int)(totalAmount * 0.05m);
        }

        public bool AddPoints(string maTV, int currentPoints, int newPoints)
        {
            return dal.UpdateDiemTichLuy(maTV, currentPoints + newPoints);
        }

        public bool UsePoints(string maTV, int currentPoints, int pointsToUse)
        {
            if (currentPoints >= pointsToUse)
            {
                return dal.UpdateDiemTichLuy(maTV, currentPoints - pointsToUse);
            }
            return false;
        }
    }
}
