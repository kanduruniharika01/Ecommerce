using ECommerce.Models;
using Ecommerce.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Customers + Managers can READ
    public class CategoriesController : BaseApiController
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // DTOs
        // ============================================================

        public record CategoryDto(string Name, string? Description);

        public class CategoryProductDto
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string ProductDescription { get; set; }
            public decimal Price { get; set; }
            public int Stockquantity { get; set; }
            public string ImageUrl { get; set; }
            public bool IsActive { get; set; }
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
        }

        // ============================================================
        // GET ALL CATEGORIES
        // GET: /api/categories
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryName,
                    c.Description
                })
                .ToListAsync();

            return Ok(categories);
        }

        // ============================================================
        // CREATE CATEGORY (MANAGER ONLY)
        // POST: /api/categories
        // ============================================================
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create([FromBody] CategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Category name is required");

            var category = new Category
            {
                CategoryName = dto.Name,
                Description = dto.Description
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = category.CategoryId }, category);
        }

        // ============================================================
        // UPDATE CATEGORY (MANAGER ONLY)
        // PUT: /api/categories/{id}
        // ============================================================
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound("Category not found");

            category.CategoryName = dto.Name;
            category.Description = dto.Description;

            await _context.SaveChangesAsync();
            return Ok(category);
        }

        // ============================================================
        // GET PRODUCTS BY CATEGORY (CUSTOMER SAFE)
        // GET: /api/categories/{id}/products
        // ============================================================
        [HttpGet("{id:int}/products")]
        public async Task<IActionResult> GetProductsByCategory(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return NotFound("Category not found");

            var products = category.Products
                .Where(p => p.isActive) // ✅ show only active products
                .Select(p => new CategoryProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    //ProductDescription = p.ProductDescription,
                    Price = p.Price,
                    Stockquantity = p.Stockquantity,
                    ImageUrl = p.ImageUrl,
                    IsActive = p.isActive,
                    CategoryId = p.CategoryId,
                    CategoryName = category.CategoryName
                })
                .ToList();

            return Ok(products);
        }
    }
}