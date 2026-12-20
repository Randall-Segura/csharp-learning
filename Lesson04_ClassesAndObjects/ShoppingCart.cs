using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_ClassesAndObjects
{
    internal class ShoppingCart
    {

        private List<Product> _products = new List<Product>();

        public int ItemCount => _products.Count;

        public void AddProduct(Product product)
        {
            _products.Add(product);

        }

        public decimal Total()
        {
            return _products.Sum(p => p.Price);
        }



    }
}
