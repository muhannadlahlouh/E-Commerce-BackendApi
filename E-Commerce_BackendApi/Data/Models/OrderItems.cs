using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_BackendApi.Data.Models
{
    public class OrderItems
    {
        [Key]
        public int Id { get; set; }
        public int Quntity {  get; set; }
        public decimal price {  get; set; }
        public decimal TotalAmount {  get; set; }
        [ForeignKey(nameof(order))]
        public int orderId { get; set; }
        public Order order { get; set; } 
        [ForeignKey(nameof(product))]
        public int ProductId { get; set; }
        public Product product { get; set; }

    }
}
