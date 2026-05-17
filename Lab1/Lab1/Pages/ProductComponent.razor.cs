using Lab1.Models;

namespace Lab1.Pages
{
    public partial class ProductComponent
    {
        public int SelectedCategoryId { get; set; }
        public ICollection<Category> Categories { get; set; }

        public ICollection<Product> AllProducts { get; set; }

        public ICollection<Product> FilteredProducts { get; set; }


        public ProductComponent()
        {
            SelectedCategoryId = 0;

            Categories = new List<Category>() 
            {
                new Category {Id =1, Name ="Electronics" },
                new Category {Id =2, Name ="Books" },
                new Category {Id =3, Name ="Clothing" },

            };

            AllProducts = new List<Product>()
            {
                new Product {Id =1, Name ="Laptop",Image="1.jpg", Price = 999.99m, CategoryId = 1 },
                new Product {Id =2, Name ="Smartphone",Image="2.jpg", Price = 499.99m, CategoryId = 1 },
                new Product {Id =3, Name ="Novel",Image="3.jpg", Price = 19.99m, CategoryId = 2 },
                new Product {Id =4, Name ="T-Shirt",Image="4.jpg", Price = 14.99m, CategoryId = 3 },
                new Product {Id =5, Name ="Poem",Image="5.jpg", Price = 199.99m, CategoryId = 2 },
                new Product {Id =6, Name ="Jeans",Image="6.jpg", Price = 49.99m, CategoryId = 3 },

            };

            FilteredProducts = AllProducts.ToList();
        }


        public void FilterByCat()
        {
            if (SelectedCategoryId == 0)
                FilteredProducts = AllProducts.ToList();
            else
                FilteredProducts = AllProducts.Where(p => p.CategoryId == SelectedCategoryId).ToList();
        }

    }
}
