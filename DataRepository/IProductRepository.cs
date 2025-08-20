using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataRepository
{
    public interface IProductRepository
    {
        List<string> GetAllProducts();
        // Method to add a new product
        void AddProduct(string name);

        void InMemoryProductRepository(string name)
        {
            // Implementation for adding a product to an in-memory repository
            Console.WriteLine($"Product '{name}' added to in-memory repository.");
        }

        void SqlProductRepository(string name)
        {
            // Implementation for adding a product to a SQL database
            Console.WriteLine($"Product '{name}' added to SQL database.");
        }
    }
}
