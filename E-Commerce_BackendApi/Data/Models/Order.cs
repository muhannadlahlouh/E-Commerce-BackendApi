using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_BackendApi.Data.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public decimal Amount {  get; set; }
        public DateTime OrderDate { get; set; }= DateTime.Now;
        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public ICollection<TrackingDetail> TrackingDetail { get; set; }
        public ICollection<OrderItems> orderItems { get; set;}

    }
}
