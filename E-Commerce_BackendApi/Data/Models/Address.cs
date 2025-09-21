using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_BackendApi.Data.Models
{
    public class Address
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Country { get; set; }
        public string City { get; set; }
        public string state { get; set; }

        [ForeignKey(nameof(user))]
        public string UserId { get; set; }
        public AppUser user { get; set; }

    }
}
