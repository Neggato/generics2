using System;
namespace generics2.Entites
{
    internal class Product  : IComparable
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product (string name, double price)
        {
            Name = name;
            Price = price;
        }

        public override string ToString()
            /*override para sobrescrever o método ToString da classe Object, para exibir as informações do produto de forma personalizada*/
        {
            return Name + ", " + Price.ToString("F2");
        }

        public int CompareTo(object? obj)
        {
            if (!(obj is Product))
            {
                throw new ArgumentException("Comparing error: argument is not a Product");
            }
            Product other = obj as Product;
            return Price.CompareTo(other.Price);
        }
    }
}
