using Lab1.Models;

namespace Lab1.Services
{
    public class ProductService : IService<Product>
    {

        private readonly ICollection<Product> AllProducts;
        public ProductService() 
        {
            AllProducts = new List<Product>()
            {
                new Product {Id =1, Name ="Laptop",Image="1.jpg", Price = 999.99m, CategoryId = 1 },
                new Product {Id =2, Name ="Smartphone",Image="2.jpg", Price = 499.99m, CategoryId = 1 },
                new Product {Id =3, Name ="Novel",Image="3.jpg", Price = 19.99m, CategoryId = 2 },
                new Product {Id =4, Name ="T-Shirt",Image="4.jpg", Price = 14.99m, CategoryId = 3 },
                new Product {Id =5, Name ="Poem",Image="5.jpg", Price = 199.99m, CategoryId = 2 },
                new Product {Id =6, Name ="Jeans",Image="6.jpg", Price = 49.99m, CategoryId = 3 },

            };
        }
        public ICollection<Product> GetAll()
        {
            return AllProducts;
        }

        public Product GetById(int id)
        {
            return AllProducts.FirstOrDefault(p => p.Id == id);
        }
    }
}
