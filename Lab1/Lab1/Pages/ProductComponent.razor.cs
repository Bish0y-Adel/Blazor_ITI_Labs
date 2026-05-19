using Lab1.Models;
using Lab1.Services;

using Microsoft.AspNetCore.Components;

namespace Lab1.Pages
{
    public partial class ProductComponent
    {
        public int SelectedCategoryId { get; set; }

        [Inject]
        public IService<Category> CatService { get; set; }
        [Inject]
        public IService<Product> ProdService { get; set; }


        public ICollection<Category> Categories { get; set; }

        public ICollection<Product> AllProducts { get; set; }

        public ICollection<Product> FilteredProducts { get; set; }


        protected override void OnInitialized()
        {
            SelectedCategoryId = 0;

            Categories = CatService.GetAll().ToList();

            AllProducts = ProdService.GetAll().ToList();

            FilteredProducts = AllProducts.ToList();
            
            base.OnInitialized();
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
