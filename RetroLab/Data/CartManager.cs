using System.Collections.Generic;
using System.Linq;

namespace RetroLab.Data
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int MaxStock { get; set; }
        public decimal Total => Price * Quantity;
    }

    public static class CartManager
    {
        public static List<CartItem> Items { get; } = new List<CartItem>();

        public static void AddItem(CartItem item)
        {
            var existing = Items.FirstOrDefault(x => x.ProductId == item.ProductId);
            if (existing != null)
            {
                if (existing.Quantity + item.Quantity <= existing.MaxStock)
                    existing.Quantity += item.Quantity;
            }
            else
            {
                Items.Add(item);
            }
        }

        public static void Clear() => Items.Clear();
    }
}