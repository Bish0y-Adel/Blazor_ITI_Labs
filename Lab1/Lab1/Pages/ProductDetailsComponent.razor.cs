using Lab1.Models;
using Lab1.Services;

using Microsoft.AspNetCore.Components;

namespace Lab1.Pages
{
    public partial class ProductDetailsComponent
    {
        [Parameter]
        public int id { get; set; }

        public Product SelectedProduct { get; set; }


        [Inject]
        public IService<Product> ProductService { get; set; }

        protected override void OnInitialized()
        {
            SelectedProduct = ProductService.GetById(id);
            base.OnInitialized();
        }
    }
}
