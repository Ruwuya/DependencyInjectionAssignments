using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataRepository
{
    public class ProductService : IProductRepository
    {
        public void AddProduct(string name)
        {
            // Implementation for adding a product to an in-memory repository
            Console.WriteLine($"Product '{name}' added to in-memory repository.");
        }

        public List<string> GetAllProducts()
        {
            // Implementation for retrieving all products from an in-memory repository
            return new List<string> { "Product1", "Product2", "Product3" };
        }
    }
}
