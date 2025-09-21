using E_Commerce_BackendApi.Data;
using E_Commerce_BackendApi.Data.Models;
using E_Commerce_BackendApi.DtoModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public ProductController(AppDbContext db)
        {
            _db = db;
        }
        private readonly AppDbContext _db;
        [HttpPost("[action]")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> AddProduct([FromForm]ProductDto product)
        {
            if (ModelState.IsValid)
            {
                using var stream=new MemoryStream();
               await product.Image.CopyToAsync(stream);


                
                var product1 = new Product
                {
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    image = stream.ToArray(),                  
                    categoryId=product.categoryId,

                };
                await _db.products.AddAsync(product1);
                await _db.SaveChangesAsync();
                return Ok(product);
               }
            return BadRequest(ModelState);
        }
        [HttpPut("[action]")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct([FromForm]ProductDto productDto,int id)
        {
            var product = await _db.products.FindAsync(id);
            if (product == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest,
                        new Response { Status = "Error", Message = "the not found Product" });
            }
            var productExist=await _db.products.AnyAsync(x => x.Id == id);
            if (!productExist) { 
                return NotFound($"the product id {id} not Exists");
            }
            if (productDto.Image != null) { 
            var stream=new MemoryStream();  
                await productDto.Image.CopyToAsync(stream);
                product.image= stream.ToArray();
            }
            product.Name = productDto.Name;
            product.Description = productDto.Description;
            product.Price = productDto.Price;
            product.categoryId = productDto.categoryId;
            _db.SaveChanges();
            return Ok(product);

        }
        [HttpDelete("[action]")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _db.products.FindAsync(id);
            if(product == null)
            {
                return NotFound($"the product id {id} not Exists");
            }
            _db.products.Remove(product);
            _db.SaveChanges();
            return Ok("Delete the Product");
        }
        [HttpGet("[action]")]
        [Authorize]
        public async Task<IActionResult> GetAllProduct()
        {
            var product = await _db.products.ToListAsync();
            return Ok(product);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _db.products.
                Include(p => p.category).FirstOrDefaultAsync(x=>x.Id==id);
            if (product == null)
            {
                return NotFound("the product not Found");
            }
            return Ok(product);
        }
    }
}
