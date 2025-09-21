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
    [Authorize(Roles ="User")]
    public class AddressController : ControllerBase
    {
        public AddressController(AppDbContext db)
        {
            _db = db;   
        }
        private readonly AppDbContext _db;
        [HttpPost]
        public async Task<IActionResult> AddAddress(DtoAddress Dtoaddress)
        {
            if (ModelState.IsValid)
            {
                var userId=User.FindFirst(ClaimTypes.NameIdentifier);
                if(userId == null)
                {
                    return StatusCode(StatusCodes.Status401Unauthorized,
                        new Response { Status = "Unauthorized", Message = "the user not Found" }

                        );
                }
                var userID=userId.Value;
                var Address = new Address
                {
                    Country = Dtoaddress.Country,
                    City = Dtoaddress.City,
                    state = Dtoaddress.state,
                    UserId=userID,
                };
                await _db.AddAsync(Address);
                await _db.SaveChangesAsync();
                return Ok(Address);

            }
            return BadRequest(ModelState);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> ViewMyAddress()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            var UserID = userId.Value;
            var Address = await _db.addresses.Where(a => a.UserId == UserID).ToListAsync();
            
            if (Address == null)
            {
                return NotFound($"the address  not Exists");
            }


            return Ok(Address);
        }
        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateMyAddress(DtoAddress Dto,int id)
        {
          var UserId=User.FindFirstValue(ClaimTypes.NameIdentifier);
            var Address=await _db.addresses.FirstOrDefaultAsync(a => a.Id == id&&a.UserId==UserId);
            if (Address == null) { 
            return NotFound("The Address  not Found");
            }
            if (UserId == null)
            {
                return Unauthorized();
            }
            Address.Country=Dto.Country;
            Address.City=Dto.City;
            Address.state=Dto.state;
            await _db.SaveChangesAsync();
            return Ok(Address);
        }
        [HttpDelete("[action]")]
        public async Task<IActionResult> DeleteMyAddress(int id)
        {
            var userId= User.FindFirstValue(ClaimTypes.NameIdentifier);
            var Address = await _db.addresses.FirstOrDefaultAsync(a=>a.Id==id&&a.UserId==userId);
            if (Address == null)
            {
                return NotFound();
            }
            _db.addresses.Remove(Address);
            await _db.SaveChangesAsync();
            return Ok("Address Delete");
        }

    }
}
