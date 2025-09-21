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
    [Authorize(Roles = "User")]
    public class PaymentuserController : ControllerBase
    {
        public PaymentuserController(AppDbContext db)
        {
            _db = db;   
        }
        private readonly AppDbContext _db;
        [HttpPost("[action]")]
        public async Task<IActionResult> addPaymentUser(DtoPayment dtoPayment)
        {
            if (ModelState.IsValid)
            {
                var userid = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userid == null)
                {
                    return StatusCode(StatusCodes.Status401Unauthorized,
                       new Response { Status = "Error", Message = "Unauthorized", Data = new { userid } });
                }
                string userId=userid.Value;
                Payment payment = new ()
                {
                    Method= dtoPayment.Method,
                    Amount= dtoPayment.Amount,
                   UserId=userId
                };
                await _db.AddAsync(payment);
                _db.SaveChanges();
                return Ok(payment);
            }
            return BadRequest();

        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Getmypayment()
        {
            var userClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userClaim == null)
            {
                return Unauthorized();
            }
            var payment = await _db.payment.Where(p => p.UserId == userClaim).ToListAsync();
            return Ok(payment);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetmypaymentById(int id)
        {
            var userClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userClaim == null)
            {
                return StatusCode(StatusCodes.Status401Unauthorized,
                      new Response { Status = "Error", Message = "Unauthorized", Data = new { userClaim } });
            
        }

            var payment = await _db.payment.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userClaim);
            if (payment==null)
            {
                return NotFound("the payment not Exists");
            }
            return Ok(payment);
        }
    }
}
