using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI
{
    public class IngredientService
    {
        private List<Ingredient> _ingredients;
        private Dictionary<string, Dictionary<string, int>> _recipes;

        public IngredientService()
        {
            // Dữ liệu giả lập ban đầu
            _ingredients = new List<Ingredient>
            {
                new Ingredient("Bắp Sweet", 10),
                new Ingredient("Nước Coca", 5),
                new Ingredient("Dầu ăn", 20),
                new Ingredient("Ly giấy", 50),
                new Ingredient("Đường", 0)
            };

            // Định nghĩa công thức (Tên món -> {Nguyên liệu: Số lượng})
            _recipes = new Dictionary<string, Dictionary<string, int>>
            {
                {
                    "CGV Combo", new Dictionary<string, int>
                    {
                        { "Bắp Sweet", 1 }, // 1 bao bắp
                        { "Đường", 1 },     // 1 bao đường
                        { "Dầu ăn", 1 },    // 1 thùng dầu
                        { "Ly giấy", 2 },   // 2 ly
                        { "Nước Coca", 1 }  // 1 nước
                    }
                }
            };
        }

        public List<Ingredient> GetAllIngredients()
        {
            return _ingredients;
        }

        public string SellProduct(string productName)
        {
            if (!_recipes.ContainsKey(productName))
            {
                return "Không tìm thấy công thức cho món này.";
            }

            var recipe = _recipes[productName];

            // 1. Kiểm tra tồn kho
            foreach (var item in recipe)
            {
                var ingredientName = item.Key;
                var requiredQty = item.Value;

                var ingredient = _ingredients.FirstOrDefault(i => i.Name == ingredientName);
                if (ingredient == null) return $"Lỗi dữ liệu: Không tìm thấy nguyên liệu {ingredientName}";

                if (ingredient.Stock < requiredQty)
                {
                    return $"Không thể bán: {ingredientName} đã hết (hoặc không đủ).";
                }
            }

            // 2. Trừ tồn kho
            foreach (var item in recipe)
            {
                var ingredientName = item.Key;
                var requiredQty = item.Value;
                var ingredient = _ingredients.FirstOrDefault(i => i.Name == ingredientName);
                ingredient.Stock -= requiredQty;
            }

            return "OK";
        }

        public void ImportIngredient(string ingredientName, int quantity)
        {
            var ingredient = _ingredients.FirstOrDefault(i => i.Name == ingredientName);
            if (ingredient != null)
            {
                ingredient.Stock += quantity;
            }
        }
    }
}
