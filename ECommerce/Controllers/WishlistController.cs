using ECommerce.Models;
using Ecommerce.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class WishlistController : BaseApiController
    {
        private readonly ApplicationDbContext _context;

        public WishlistController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /api/wishlist – get current user’s wishlist
        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var wishlist = await _context.Wishlists
                .Include(w => w.WishlistItems)
                .ThenInclude(wi => wi.Product)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wishlist == null)
                return NotFound("Wishlist not found for user.");

            var dto = new WishlistDto
            {
                WishlistId = wishlist.WishlistId,
                Items = wishlist.WishlistItems.Select(wi => new WishlistItemDto
                {
                    WishlistItemId = wi.WishlistItemId,
                    ProductId = wi.ProductId,
                    ProductName = wi.Product?.ProductName,
                    Description = wi.Product?.ProductDescription,
                    UnitPrice = wi.Product?.Price ?? 0,
                    ImageUrl = wi.Product?.ImageUrl
                }).ToList()
            };

            return Ok(dto);
        }

        // POST /api/wishlist/items – add item { productId }
        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddWishlistItemDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var wishlist = await _context.Wishlists
                .Include(w => w.WishlistItems)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wishlist == null)
            {
                wishlist = new Wishlist { UserId = userId, WishlistItems = new List<WishlistItem>() };
                _context.Wishlists.Add(wishlist);
            }

            if (!wishlist.WishlistItems.Any(wi => wi.ProductId == dto.ProductId))
            {
                var newItem = new WishlistItem { ProductId = dto.ProductId };
                wishlist.WishlistItems.Add(newItem);
                await _context.SaveChangesAsync();

                var product = await _context.Products.FindAsync(dto.ProductId);

                var itemDto = new WishlistItemDto
                {
                    WishlistItemId = newItem.WishlistItemId,
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Description = product.ProductDescription,
                    UnitPrice = product.Price,
                    ImageUrl = product.ImageUrl
                };

                return Ok(itemDto);
            }

            return Ok("Item already exists in wishlist.");
        }

        // DELETE /api/wishlist/items/{wishlistItemId} – remove item
        [HttpDelete("items/{wishlistItemId}")]
        public async Task<IActionResult> RemoveItem(int wishlistItemId)
        {
            var item = await _context.WishlistItems.FindAsync(wishlistItemId);
            if (item == null)
                return NotFound("Wishlist item not found.");

            _context.WishlistItems.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST /api/wishlist/move/{wishlistItemId} – move item to cart
        [HttpPost("move/{wishlistItemId}")]
        public async Task<IActionResult> MoveToCart(int wishlistItemId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var wishlistItem = await _context.WishlistItems
                .Include(wi => wi.Product)
                .Include(wi => wi.Wishlist)
                .FirstOrDefaultAsync(wi => wi.WishlistItemId == wishlistItemId
                                           && wi.Wishlist.UserId == userId);

            if (wishlistItem == null)
                return NotFound("Wishlist item not found.");

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId, CartItems = new List<CartItem>() };
                _context.Carts.Add(cart);
            }

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == wishlistItem.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += 1;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    ProductId = wishlistItem.ProductId,
                    Quantity = 1
                });
            }

            _context.WishlistItems.Remove(wishlistItem);
            await _context.SaveChangesAsync();

            return Ok("Item moved from wishlist to cart.");
        }
    }

    // DTOs
    public class WishlistDto
    {
        public int WishlistId { get; set; }
        public List<WishlistItemDto> Items { get; set; }
    }

    public class WishlistItemDto
    {
        public int WishlistItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public string ImageUrl { get; set; }
    }

    public class AddWishlistItemDto
    {
        public int ProductId { get; set; }
    }
}
