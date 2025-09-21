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
    public class OrderController : ControllerBase
    {
        public OrderController(AppDbContext db)
        {
            _db = db;
        }
       
        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
        private readonly AppDbContext _db;
        [HttpPost("[action]")]
        [Authorize(Roles ="User")]
        public async Task<IActionResult> CreateOrder(Dtoorder dtoorder)
        {
            if (ModelState.IsValid) { 
                var userId=GetUserId();
                if (userId == null) { 
                return Unauthorized();
                }
                Order order = new()
                {
                    UserId = userId,
                    Amount = dtoorder.Items.Sum(i=>i.price*i.Quntity),
                    orderItems = new List<OrderItems>()
                };
              await _db.AddAsync(order);
                await _db.SaveChangesAsync();
                foreach (var item in dtoorder.Items)
                {
                    OrderItems items = new OrderItems()
                    {
                        Quntity=item.Quntity,
                        price=item.price,
                        ProductId=item.ProductId,
                        orderId=order.Id,
                        TotalAmount=item.price*item.Quntity,
                    };
                    order.orderItems.Add(items);
                }


                TrackingDetail tracking = new()
                {
                    Status="Pending",
                    OrderId=order.Id
                    
                };
                _db.trackings.Add(tracking);
                await _db.SaveChangesAsync();
                
                var orderitems = await _db.orders.Where(o => o.Id == order.Id).Include(o => o.orderItems).Include(o=>o.TrackingDetail).FirstOrDefaultAsync();
                return Ok(orderitems);
            }
            return BadRequest(ModelState);
        }
        [HttpGet("[action]")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetOrder()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            else { 
            var order = await _db.orders.Where(o=>o.UserId==userId).Include(o => o.orderItems).Include(o => o.TrackingDetail).ToListAsync();
            if(order == null)
            {
                return NotFound();
            }
              
            return Ok(order);
}
        }
        [HttpGet("[action]")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId==null)
            {
                return Unauthorized();
            }
            var order = await _db.orders.Where(o=>o.Id==id&& o.UserId == userId).Include(o => o.orderItems).Include(o => o.TrackingDetail).ToListAsync();
            if (order == null)
            {
                return NotFound($"the order {id} isn`t Exists");
            }
            return Ok(order);
        }


    }
}
