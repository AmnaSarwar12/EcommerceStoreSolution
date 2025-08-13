using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Web.Pages.Orders
{
    public class DetailsModel : PageModel
    {
        private readonly ECommerceDbContext _db;

        public DetailsModel(ECommerceDbContext db)
        {
            _db = db;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }
        public Order order {  get; set; }
        public async Task<IActionResult> OnGetAsync()
        {
            order = await _db.Orders.Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == Id);

            if(order == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
