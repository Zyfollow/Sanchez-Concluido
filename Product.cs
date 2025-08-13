using System;

namespace SanchezPronto
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public bool IsActive { get; set; }

        public Product(int id, string name, decimal price, string category, bool isActive)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
            IsActive = isActive;
        }

        public decimal ApplyDiscount(decimal percentage)
        {
            if (percentage < 0 || percentage > 100)
            {
                throw new ArgumentOutOfRangeException("O percentual de desconto deve ser entre 0 e 100.");
            }
            return Price - (Price * percentage / 100);
        }
    }
}
