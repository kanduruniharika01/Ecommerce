using Ecommerce.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class OrderDetailsController : BaseApiController
    {
        private readonly ApplicationDbContext _context;

        public OrderDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================================
        //   GET ORDER DETAILS WITH ITEMS
        //   GET /api/orderdetails/{orderId}
        // ==========================================================
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.OrderId == orderId && o.UserId == userId)
                .Select(o => new
                {
                    orderId = o.OrderId,
                    orderDate = o.OrderDate,
                    totalPrice = o.TotalPrice,
                    status = "Processing",

                    items = o.OrderItems.Select(oi => new
                    {
                        productId = oi.ProductId,
                        productName = oi.Product.ProductName,
                        imageUrl = oi.Product.ImageUrl,
                        quantity = oi.Quantity,
                        unitPrice = oi.UnitPrice,
                        subtotal = oi.UnitPrice * oi.Quantity
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (order == null)
                return NotFound("Order not found.");

            return Ok(order);
        }
    }
}