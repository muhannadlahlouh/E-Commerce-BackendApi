using System.Net.WebSockets;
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
    [Authorize(Roles = "Admin")]
    public class OrderAdminController : ControllerBase
    {
        public OrderAdminController(AppDbContext db)
        {
            _db = db;
        }
        private readonly AppDbContext _db;

        [HttpGet("[action]")]

        public async Task<IActionResult> GetAllOrder()
        {
            var orders = await _db.orders.Include(o => o.orderItems).Include(o => o.TrackingDetail).ToListAsync();
            if (orders == null)
            {
                return NotFound($"the order isn`t Exists");
            }

            return Ok(orders);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var orders = await _db.orders.Where(o => o.Id == id).Include(o => o.orderItems).Include(o => o.TrackingDetail).ToListAsync();
            if (orders == null)
            {
                return NotFound($"the order isn`t Exists");
            }

            return Ok(orders);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddTracking(TrackingDetails tracking)
        {
            var orderId = await _db.orders.FindAsync(tracking.OrderId);
            if (orderId == null) {
                return NotFound();
            }
            TrackingDetail trackingDetail = new TrackingDetail()
            {
                Status = tracking.Status,
                OrderId = tracking.OrderId,
            };
            _db.trackings.Add(trackingDetail);
            await _db.SaveChangesAsync();
            return Ok(trackingDetail);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromBody]string status,int id )
        {
            var tracking = await _db.trackings.Where(t => t.OrderId == id).OrderByDescending(t => t.Id).FirstOrDefaultAsync();
            if (tracking == null)
            {
                return NotFound("no Tracking Found for order");
            }
            tracking.Status = status;
            await _db.SaveChangesAsync();
            return Ok("Order status updated");
        }
        [HttpDelete("[action]")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order= await _db.orders.Include(o=>o.orderItems).Include(o=>o.TrackingDetail).SingleOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound($"the order{id} not Exist");
            }
            _db.ordersItems.RemoveRange(order.orderItems);
            _db.trackings.RemoveRange(order.TrackingDetail);
            _db.orders.RemoveRange(order);
            await _db.SaveChangesAsync();
            return Ok("Success");
        }
    }
}
