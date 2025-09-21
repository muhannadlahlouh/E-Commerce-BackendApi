using E_Commerce_BackendApi.Data;
using E_Commerce_BackendApi.Data.Models;
using E_Commerce_BackendApi.DtoModels.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        public CategoryController(AppDbContext db)
        {
            _db = db;
        }
        private readonly AppDbContext _db;

        [HttpGet("[action]")]
        [Authorize]

        public async Task<IActionResult> GetAllCategories()
        {
            var catego = await _db.categories.ToListAsync();
            return Ok(catego);

        }
        [HttpPost("[action]")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCategory([FromForm]DtoCategory category)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var cate = new Category
                {
                    Name = category.Name
                };
                await _db.categories.AddAsync(cate);
                await _db.SaveChangesAsync();
                return Ok(category);
            }
        }
        [HttpPut("[action]")]
       [Authorize(Roles = "Admin")]
        public async Task<IActionResult> updateCategory([FromBody] DtoCategory category,int id)
        {
            var cate = await _db.categories.FindAsync(id);
            if (cate == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest,
                        new Response { Status = "Error", Message = "the not found Category" });
            }
          cate.Name = category.Name;
            _db.SaveChanges();
            return Ok(cate);

        }
        [Authorize(Roles = "Admin")] 
        [HttpDelete]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var cate = await _db.categories.SingleOrDefaultAsync(x => x.Id == id);
            if (cate == null)
            {
                return NotFound($"the id{id}Not exist");
            }
            _db.categories.Remove(cate);
            _db.SaveChanges();
            return Ok(cate);
        }

    }
}
