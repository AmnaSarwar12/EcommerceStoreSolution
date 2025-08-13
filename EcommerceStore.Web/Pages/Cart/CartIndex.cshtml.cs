using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EcommerceStore.Web.Pages.Cart
{
    public class CartIndexModel : PageModel
    {
        private readonly ECommerceDbContext _db;

        public CartIndexModel(ECommerceDbContext db)
        {
            _db = db;
        }

        public IList<CartItem> CartItems { get; set; }
        public decimal TotalCost { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("JWTToken");
            if(string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Account/LoginPage");
            }
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var userIdClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if(string.IsNullOrEmpty(userIdClaim))
            {
                return RedirectToPage("Account/LoginPage");
            }
            int userId = int.Parse(userIdClaim);

            CartItems = await _db.CartItems
                .Include(c=>c.Product)
                .Where(c=>c.UserId == userId)
                .ToListAsync();

            TotalCost = CartItems.Sum(item => item.Product.Price * item.Quantity);

            return Page();
        }

        public async Task<IActionResult> OnPostCheckoutAsync()
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var userIdClaim = jwt.Claims.FirstOrDefault(c=>c.Type == ClaimTypes.NameIdentifier)?.Value;
            if(string.IsNullOrEmpty(userIdClaim))
            {
                return RedirectToPage("/Account/LoginPage");
            }

            var UserId = int.Parse(userIdClaim);
            var cartItems =await _db.CartItems
                .Include(c=>c.Product)
                .Where(c => c.UserId == UserId)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Message"] = "Your cart is empty.";
                return RedirectToPage("/Cart/Index");
            }
            //calculate total amount
            var totalAmount = cartItems.Sum(c=>c.Product.Price * c.Quantity);

            //create new order
            var order = new Order
            {
                UserId = UserId,
                TotalAmount = totalAmount,
                OrderItems = cartItems.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    UnitPrice = c.Product.Price
                }).ToList()
            };

            //save order to db
            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(cartItems);
            await _db.SaveChangesAsync();
            // Store the OrderId in TempData to use on the payment page
            TempData["OrderId"] = order.Id;
            TempData["OrderTotal"] = totalAmount.ToString("C");
            //TempData["Message"] = "checkout complete. thankyou for your order";
            return RedirectToPage("/Cart/Payment", new { OrderId = order.Id });

        }

        public async Task<IActionResult> OnPostUpdateQuantityAsync(int ProductId, int Quantity)
        {
            var UserId = HttpContext.Session.GetString("UserId");
            var item = await _db.CartItems
                .FirstOrDefaultAsync(c=>c.ProductId == ProductId && c.UserId == int.Parse(UserId));
            if(item != null && Quantity > 0)
            {
                item.Quantity = Quantity;
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();

        }

        public async Task<IActionResult> OnPostRemoveItemAsync(int ProductId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var item = await _db.CartItems.FirstOrDefaultAsync(c => c.ProductId == ProductId && c.UserId == int.Parse(userId));
            if(item != null)
            {
                _db.CartItems.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }
        
    }
}
