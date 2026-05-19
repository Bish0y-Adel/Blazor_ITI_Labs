using Lab1.Models;

namespace Lab1.Services
{
    public class CategoryService : IService<Category>
    {
        private readonly ICollection<Category> categories;
        public CategoryService() 
        {
            categories = new List<Category>()
            {
                new Category {Id =1, Name ="Electronics" },
                new Category {Id =2, Name ="Books" },
                new Category {Id =3, Name ="Clothing" },
            };
        }
        public ICollection<Category> GetAll()
        {
            return categories;
        }

        public Category GetById(int id)
        {
            return categories.FirstOrDefault(c => c.Id == id);
        }
    }
}
