using Lab1.Models;
using Lab1.Services;

using Microsoft.AspNetCore.Components;

namespace Lab1.Pages
{
    public partial class EditProductComponent
    {
        [Parameter]
        public int id { get; set; }

        public Product SelectedProduct { get; set; }

        public ICollection<Category> CatList { get; set; }

        [Inject]
        public NavigationManager NavManager { get; set; }

        [Inject]
        public IService<Category> CategoryService { get; set; }

        [Inject]
        public IService<Product> ProductService { get; set; }

        protected override void OnInitialized()
        {
            SelectedProduct = ProductService.GetById(id);
            CatList = CategoryService.GetAll().ToList();
            base.OnInitialized();
        }

        public void Save()
        {
            //save to database
            NavManager.NavigateTo("/products");
        }
    }
}
