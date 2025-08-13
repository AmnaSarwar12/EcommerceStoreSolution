using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Web.Pages.Cart
{
    public class PaymentModel : PageModel
    {
        private readonly ECommerceDbContext _db;

        public PaymentModel(ECommerceDbContext db)
        {
            _db = db;
        }

        [BindProperty(SupportsGet = true)]
        public int OrderId {  get; set; }
        public decimal TotalAmount { get; set; }
        public async Task<IActionResult> OnGetAsync() 
        {
            var order = await _db.Orders.AsNoTracking().FirstOrDefaultAsync(o=>o.Id == OrderId);
            if(order == null)
            {
                return NotFound();
            }
            TotalAmount = order.TotalAmount;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var order = await _db.Orders.FirstOrDefaultAsync(o=>o.Id == OrderId);
            if( order == null )
            {
                return NotFound();
            }
            order.OrderDate = DateTime.Now;
            _db.SaveChanges();
            return RedirectToPage("/Orders/Details", new { id = OrderId });
        }
    }
}
