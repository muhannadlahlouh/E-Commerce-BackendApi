using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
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
    public class CartController : ControllerBase
    {
        public CartController(AppDbContext db)
        {
            _db = db;
        }
        private readonly AppDbContext _db;
        [HttpPost("[action]")]
        [Authorize]
        public async Task<IActionResult> addCart(DtoCart dtoCart)
        {
            
           
            if (ModelState.IsValid)
            {
                var UserClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (UserClaim == null)
                {
                    return StatusCode(StatusCodes.Status401Unauthorized,
                        new Response { Status = "Error", Message = "Unauthorized",Data =new { UserClaim } });
                }
                string userId = UserClaim.Value;
                Cart cart = new()
                {
                    userId = userId,
                    CartProducts=new List<CartProduct>()
                };
                await _db.cart.AddAsync(cart);
                await _db.SaveChangesAsync();
                foreach (var item in dtoCart.dtoProductCarts)
                {

                    CartProduct cartProduct = new()
                    {
                        ProductId = item.ProductId,
                        CartId=cart.Id,
                        Quntity = item.Quntity,
                    };
                   cart.CartProducts.Add(cartProduct);
                }
                await _db.SaveChangesAsync();
                var Cart = await _db.cart.Where(p => p.Id == cart.Id).Include(cp => cp.CartProducts).FirstOrDefaultAsync();
                return Ok("Sucess");
            }
            return BadRequest();
        }
        [HttpDelete("[action]")]
        public async Task<IActionResult>DeleteOne(int id)
        {
            var Cart = await _db.cart.FindAsync(id);
            if (Cart == null)
            {
                return NotFound($"the cart {id} not Exists");
            }
            _db.cart.Remove(Cart);
             _db.SaveChanges();
            return Ok("delete the item");
        }

    }
}
