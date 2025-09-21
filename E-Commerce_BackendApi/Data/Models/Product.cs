using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace E_Commerce_BackendApi.Data.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public byte[] image { get; set; }
      
       
        [ForeignKey(nameof(category))]
        public int categoryId { get; set; }
        public Category category { get; set; }
        public ICollection<CartProduct> CartProducts { get; set; }
        public ICollection<OrderItems>orderItems { get; set; }
    }
}
