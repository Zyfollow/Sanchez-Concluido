namespace SanchezPronto
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProductManager
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public List<Product> GetActiveProducts()
        {
            return products.Where(p => p.IsActive).ToList();
        }

        public Product GetMostExpensiveProduct()
        {
            if (products.Count == 0)
            {
                throw new InvalidOperationException("Não há produtos cadastrados.");
            }
            return products.OrderByDescending(p => p.Price).First();
        }

        public decimal CalculateTotalValue()
        {
            return GetActiveProducts().Sum(p => p.Price);
        }
    }
}
