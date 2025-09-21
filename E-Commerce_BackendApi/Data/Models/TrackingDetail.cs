using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_BackendApi.Data.Models
{
    public class TrackingDetail
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Status { get; set; }
        [ForeignKey(nameof(order))]
        public int OrderId {  get; set; }
        public Order order { get; set; }
    }
}
