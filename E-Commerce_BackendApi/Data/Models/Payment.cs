using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;

namespace E_Commerce_BackendApi.Data.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Method { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [ForeignKey(nameof(user))]
        public string UserId { get; set; }
        public AppUser user { get; set; }

    }
}
