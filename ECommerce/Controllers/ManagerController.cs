
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ManagerController : BaseApiController
    {
        private readonly Ecommerce.Data.ApplicationDbContext _context;

        public ManagerController(Ecommerce.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/manager/get/5
        //[HttpGet("get/{id:int}")]
        //public async Task<ActionResult> Get(int id)
        //{
        //    if (id != CurrentUserId) return Forbid();

        //    var manager = await _context.Managers
        //        .Where(m => m.ManagerId == id)
        //        .Select(m => new
        //        {
        //            m.ManagerId,
        //            m.Name,
        //            User = new { m.Manage.UserId, m.Manage.Name, m.Manage.Email },
        //            Products = m.Products.Select(p => new { p.ProductId, p.ProductName, p.Price })
        //        })
        //        .FirstOrDefaultAsync();

        //    return manager == null ? NotFound() : Ok(manager);
        //}
        [HttpGet("get/{id:int}")]
        public async Task<ActionResult> Get(int id)
        {

            if (id != CurrentUserId) return Forbid();
            var x = await _context.Users.FirstAsync(x => x.UserId == id);
            /*if (x.Age <= 0) { return BadRequest("Age must be a positive integer."); }*/
            var p = await _context.Users.Where(x => x.UserId == id)
                    .Select(x => new { x.Name, x.Email, x.Phone }).FirstOrDefaultAsync();
            return p == null ? NotFound() : Ok(p);
        }

        //public record UpdateDto(string? Name);

        //// POST: api/manager/update/5
        //[HttpPost("update/{id:int}")]
        //public async Task<ActionResult> Update(int id, [FromBody] UpdateDto dto)
        //{
        //    if (id != CurrentUserId) return Forbid();

        //    var manager = await _context.Managers.FirstOrDefaultAsync(m => m.ManagerId == id);
        //    if (manager == null) return NotFound();

        //    if (dto.Name != null) manager.Name = dto.Name;

        //    await _context.SaveChangesAsync();
        //    return Ok();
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

    }
}
