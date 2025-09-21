using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_BackendApi.Data.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(appUser))]
        public string userId { get; set; }
        public AppUser appUser { get; set; }
        public ICollection<CartProduct> CartProducts { get; set; }
    }
}
