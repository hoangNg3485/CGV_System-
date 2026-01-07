using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DAL.Model1;

namespace BUS
{
    public class SanPhamBUS
    {
        private SanPhamDAL dal = new SanPhamDAL();

        public List<SanPham> GetAllProducts()
        {
            return dal.GetAllSanPhams();
        }

        public SanPham GetProductById(string id)
        {
            return dal.GetSanPhamByID(id);
        }

        public decimal CalculateExtraPrice(string flavor, string drink)
        {
            decimal extra = 0;
            if (flavor == "Cheese Popcorn") extra += 10000;
            if (flavor == "Mix Popcorn") extra += 19000;
            if (flavor == "Caramel Popcorn") 
            {
            }

            if (drink == "Milk Tea" || drink == "Lychee Tea") extra += 15000;

            return extra;
        }
    }
}
