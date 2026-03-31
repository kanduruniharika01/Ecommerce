using Ecommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class OrdersController : BaseApiController
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================================
        //        PLACE ORDER (POST: /api/orders/place)
        // ==========================================================
        [HttpPost("place")]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest("Cart is empty.");

            // Create order
            var order = new Order
            {
                UserId = userId,
                TotalPrice = dto.Total,
                OrderDate = DateTime.UtcNow,

                ShippingName = dto.Shipping.Name,
                ShippingEmail = dto.Shipping.Email,
                ShippingPhone = dto.Shipping.Phone,
                ShippingAddress = dto.Shipping.Address,
                ShippingCity = dto.Shipping.City,
                ShippingPostalCode = dto.Shipping.PostalCode,
                PaymentMethod = dto.Shipping.Payment
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Add items
            foreach (var item in dto.Items)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };

                _context.OrderItems.Add(orderItem);
            }

            // CLEAR CART after placing order
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null)
            {
                _context.CartItems.RemoveRange(cart.CartItems);
            }

            await _context.SaveChangesAsync();

            // Frontend expects: id, total, deliveryDate
            return Ok(new
            {
                id = order.OrderId,
                total = order.TotalPrice,
                deliveryDate = DateTime.UtcNow.AddDays(4)
            });
        }


        // ==========================================================
        //     GET ALL ORDERS FOR A USER  (/api/orders/getall/{id})
        // ==========================================================
        [HttpGet("getall/{userId}")]
        public async Task<IActionResult> GetAllOrders(int userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    orderId = o.OrderId,
                    productName = "Order #" + o.OrderId,
                    status = "Processing",
                    totalPrice = o.TotalPrice,
                    orderDate = o.OrderDate
                })
                .ToListAsync();

            return Ok(orders);
        }
    }



    // ==========================================================
    //            DTOs (No conflict with CartItemDto!)
    // ==========================================================

    public class PlaceOrderDto
    {
        public int UserId { get; set; }
        public List<OrderItemRequestDto> Items { get; set; }
        public decimal Total { get; set; }
        public ShippingDto Shipping { get; set; }
    }

    // Unique name to avoid conflict with CartItemDto
    public class OrderItemRequestDto
    {
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class ShippingDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Payment { get; set; }
    }
}