
using ECommerce.Entities;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class ProductController : BaseApiController
    {
        private readonly Ecommerce.Data.ApplicationDbContext _context;

        public ProductController(Ecommerce.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        // DTO for product
        public record ProductDto(string? ProductName, string? ProductDescription, decimal? Price, int? StockQuantity, string? ImageUrl, string? ImageUrl1, string? ImageUrl2, string? ImageUrl3, string? ImageUrl4, string? ImageUrl5, string? ImageUrl6, string? ImageUrl7, int? CategoryId, bool? isActive);

        // GET: api/product/getall
        //[HttpGet("getall")]
        //public async Task<ActionResult> GetAll()
        //{
        //    var products = await _context.Products.ToListAsync();
        //    return Json(products);
        //}
        [HttpGet("getall")]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Price,
                    p.ImageUrl,   // primary image only
                    p.CategoryId,
                    p.isActive
                })
                .ToListAsync();

            return Ok(products);
        }
        // GET: api/product/get/{id}
        //[HttpGet("get/{id}")]
        //public async Task<IActionResult> Details(int id)
        //{
        //    var product = await _context.Products
        //        .Include(p => p.Images)
        //        .Include(p => p.Features)
        //        .FirstOrDefaultAsync(p => p.ProductId == id);

        //    if (product == null)
        //        return NotFound();

        //    return Ok(new
        //    {
        //        product.ProductId,
        //        product.ProductName,
        //        product.ProductDescription,
        //        product.Price,
        //        product.Stockquantity,
        //        product.CategoryId,
        //        product.isActive,

        //        images = product.Images.Select(i => i.ImageUrl),
        //        features = product.Features.Select(f => f.Feature)
        //    });
        //}
        [HttpGet("get/{id}")]

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        // POST: api/product/create
        [HttpPost("create")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                ProductDescription = dto.ProductDescription,
                Price = dto.Price ?? 0,
                Stockquantity = dto.StockQuantity ?? 0,
                ImageUrl = dto.ImageUrl,
                ImageUrl1 = dto.ImageUrl1,
                ImageUrl2 = dto.ImageUrl2,
                ImageUrl3 = dto.ImageUrl3,
                ImageUrl4= dto.ImageUrl4,
                ImageUrl5= dto.ImageUrl5,
                ImageUrl6= dto.ImageUrl6,
                ImageUrl7= dto.ImageUrl7,
                CategoryId = dto.CategoryId ?? 0,
                isActive = dto.isActive ?? true
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        // POST: api/product/update/{id}
        [HttpPost("update/{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Edit(int id, [FromBody] ProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            if (dto.ProductName != null) product.ProductName = dto.ProductName;
            if (dto.ProductDescription != null) product.ProductDescription = dto.ProductDescription;
            if (dto.Price.HasValue) product.Price = dto.Price.Value;
            if (dto.StockQuantity.HasValue) product.Stockquantity = dto.StockQuantity.Value;
            if (dto.ImageUrl != null) product.ImageUrl = dto.ImageUrl;
            if (dto.ImageUrl1 != null) product.ImageUrl1 = dto.ImageUrl1;
            if (dto.ImageUrl2 != null) product.ImageUrl2 = dto.ImageUrl2;
            if (dto.ImageUrl3 != null) product.ImageUrl3 = dto.ImageUrl3;
            if (dto.ImageUrl4 != null) product.ImageUrl4 = dto.ImageUrl4;
            if (dto.ImageUrl5 != null) product.ImageUrl5 = dto.ImageUrl5;
            if (dto.ImageUrl6 != null) product.ImageUrl6 = dto.ImageUrl6;
            if (dto.ImageUrl7 != null) product.ImageUrl7 = dto.ImageUrl7;
            if (dto.CategoryId.HasValue) product.CategoryId = dto.CategoryId.Value;
            if (dto.isActive.HasValue) product.isActive = dto.isActive.Value;

            _context.Update(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        // DELETE: api/product/delete/{id}
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}

