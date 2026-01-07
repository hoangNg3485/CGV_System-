using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI
{
    public class Ingredient
    {
        public string Name { get; set; }
        public int Stock { get; set; }
        public string Status
        {
            get
            {
                if (Stock == 0) return "Hết hàng";
                if (Stock <= 5) return "Sắp hết";
                return "Đủ hàng";
            }
        }

        public Ingredient(string name, int stock)
        {
            Name = name;
            Stock = stock;
        }
    }
}
