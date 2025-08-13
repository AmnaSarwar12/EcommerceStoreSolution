using EcommerceStore.Api.DTO;
using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Security.Claims;

namespace EcommerceStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ECommerceDbContext _db;

        public CartController(ECommerceDbContext db)
        {
            _db = db;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] CartDto carts)
        {
            var existingItem = _db.CartItems.FirstOrDefault(c=>c.ProductId == carts.ProductId && c.UserId == carts.UserId);
            if(existingItem != null)
            {
                existingItem.Quantity += carts.Quantity;
            }
            else
            {
                var newCartItem = new CartItem
                {
                    ProductId = carts.ProductId,
                    Quantity = carts.Quantity,
                    UserId = carts.UserId
                };

                _db.CartItems.Add(newCartItem);
            }
                
            
            await _db.SaveChangesAsync();
            return Ok(new {message="Cart Update"});
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CartItem>>> getCart()
        {
            var userId = GetUserId() ;
            var cartItems = await _db.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return Ok(cartItems);
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var userId = GetUserId();
            var cartItem = await _db.CartItems.FirstOrDefaultAsync(c=>c.UserId == userId && c.ProductId == productId);
            if(cartItem == null)
            {
                return NotFound();
            }
            
            _db.CartItems.Remove(cartItem);
            await _db.SaveChangesAsync();
            return Ok("Product Removed Successfully");
        }

    }
}
