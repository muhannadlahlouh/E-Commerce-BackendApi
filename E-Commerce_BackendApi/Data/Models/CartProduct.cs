using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_BackendApi.Data.Models
{
    public class CartProduct
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(product))]
        public int ProductId { get; set; }
        public Product product { get; set; }
        [ForeignKey(nameof(carts))]
        public int CartId { get; set; }
        public Cart carts { get; set; }
        public int Quntity {  get; set; }
    }
}
