using System.Collections.Generic;
using System.Linq;
using MotiMoti.Models;

namespace MotiMoti.Data
{
    public static class Cart
    {
        private static List<CartItem> _items = new List<CartItem>();

        public static List<CartItem> Items => _items;

        public static void AddProduct(Product product)
        {
            var existingItem = _items.FirstOrDefault(item => item.Product.Id == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                _items.Add(new CartItem
                {
                    Product = product,
                    Quantity = 1
                });
            }
        }

        public static void RemoveProduct(int productId)
        {
            var item = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public static decimal GetTotalPrice()
        {
            return _items.Sum(item => item.Total);
        }

        public static int GetItemsCount()
        {
            return _items.Sum(item => item.Quantity);
        }

        public static void Clear()
        {
            _items.Clear();
        }
    }
}