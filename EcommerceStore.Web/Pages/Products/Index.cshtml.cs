using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Web.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ECommerceDbContext _db;

        public IndexModel(ECommerceDbContext db)
        {
            _db = db;
        }

        public IList<Product> Products { get; set; }
        public async Task OnGetAsync()
        {
            Products = await _db.Products.ToListAsync();
        }
    }
}
