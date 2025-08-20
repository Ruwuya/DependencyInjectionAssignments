namespace DataRepository
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            // Create an instance of ProductService
            IProductRepository productService = new ProductService();
            // Add a product
            productService.AddProduct("Sample Product");
            // Retrieve all products
            List<string> products = productService.GetAllProducts();
            // Display all products
            Console.WriteLine("Products in the repository:");
            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
            // Example of using the InMemoryProductRepository method
            productService.InMemoryProductRepository("In-Memory Product");
            // Example of using the SqlProductRepository method
            productService.SqlProductRepository("SQL Product");

        }
    }
}
