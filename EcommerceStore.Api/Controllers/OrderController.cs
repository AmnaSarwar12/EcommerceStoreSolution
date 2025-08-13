using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EcommerceStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly ECommerceDbContext _db;

        public OrderController(ECommerceDbContext db)
        {
            _db = db;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var userId = GetUserId();
            var cartItem = await _db.CartItems
                .Include(c=>c.Product)
                .Where(c=>c.UserId == userId)
                .ToListAsync();

            if(!cartItem.Any())
            {
                return BadRequest("Your Cart is Empty");
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = cartItem.Sum(item => item.Product.Price * item.Quantity),
                OrderItems = cartItem.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                }).ToList()
            };

            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(cartItem);
            await _db.SaveChangesAsync();
            return Ok(new {message = "Order Placed Successfully", order.Id});
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var userId = GetUserId();
            var order = await _db.Orders
                .Where(o=>o.UserId == userId)
                .OrderByDescending(o=>o.OrderDate)
                .ToListAsync();

            return Ok(order);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var userId = GetUserId();
            var order = await _db.Orders
                .Include(o=>o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o=>o.Id == id && o.UserId == userId);

            if(order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }
    }
}
