
using Ecommerce.Data;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer,Admin")]
    public class CustomerController : BaseApiController
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/customer/get/5
        [HttpGet("get/{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            if (id != CurrentUserId) return Forbid();

            //var customer = await _context.Customers
            //    .Where(c => c.CustomerId == id)
            //    .Select(c => new
            //    {
            //        c.CustomerId,
            //        c.Name,
            //        c.Address,
            //        c.City,
            //        c.Phone,
            //        User = new { c.Cust.UserId, c.Cust.Name, c.Cust.Email }
            //    })
            //    .FirstOrDefaultAsync();

            //return customer == null ? NotFound() : Ok(customer);
            var x = await _context.Users.FirstAsync(x => x.UserId == id);
            /*if (x.Age <= 0) { return BadRequest("Age must be a positive integer."); }*/
            var p = await _context.Users.Where(x => x.UserId == id)
                    .Select(x => new { x.Name, x.Email, x.Phone }).FirstOrDefaultAsync();
            return p == null ? NotFound() : Ok(p);
        }

        //public record UpdateDto(string? Name, string? Address, string? City, string? Phone);

        // PUT: api/customer/update/5
        //[HttpPut("update/{id:int}")]
        //public async Task<ActionResult> Update(int id, [FromBody] UpdateDto dto)
        //{
        //    if (id != CurrentUserId) return Forbid();

        //    var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
        //    if (customer == null) return NotFound();

        //    if (dto.Name != null) customer.Name = dto.Name;
        //    if (dto.Address != null) customer.Address = dto.Address;
        //    if (dto.City != null) customer.City = dto.City;
        //    if (dto.Phone != null) customer.Phone = dto.Phone;

        //    await _context.SaveChangesAsync();
        //    return Ok(customer);
        //}
        public record UpdateDto(string? Name, string? Phone, int Age, string? Gender);
        [HttpPost("update/{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateDto dto)
        {
            if (id != CurrentUserId) return Forbid();
            var agent = await _context.Users.FirstOrDefaultAsync(x => x.UserId == id);
            if (agent == null) return NotFound();
            if (dto.Name != null) agent.Name = dto.Name;
            if (dto.Phone != null) agent.Phone = dto.Phone;

            await _context.SaveChangesAsync();
            return Ok();
        }
        // GET: api/customer/getall
        //[HttpGet("getall")]
        //[Authorize(Roles = "Admin")]
        //public async Task<ActionResult> GetAll()
        //{
        //    var customers = await _context.Customers
        //        .Select(c => new
        //        {
        //            c.CustomerId,
        //            c.Name,
        //            c.City,
        //            c.Phone
        //        })
        //        .ToListAsync();

        //    return Ok(customers);
        //}
    }
}

