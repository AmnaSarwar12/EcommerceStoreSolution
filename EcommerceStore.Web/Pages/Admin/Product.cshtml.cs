using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Web.Pages.Admin
{
    public class ProductModel : PageModel
    {
        private readonly ECommerceDbContext _db;

        public ProductModel(ECommerceDbContext db)
        {
            _db = db;
        }

        public List<Product> ProductList {  get; set; }
        public async Task OnGetAsync()
        {
            ProductList = await _db.Products.ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int Id)
        {
            var product = await _db.Products.FindAsync(Id);
            if(product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
