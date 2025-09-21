using Microsoft.AspNetCore.Identity;

namespace E_Commerce_BackendApi.Data.Models
{
    public class AppUser:IdentityUser
    {
        public ICollection<Payment> payments { get; set; }
        public virtual ICollection<Address> addresses { get; set; }
        public ICollection<Order> orders { get; set; }
        public ICollection<Cart> carts { get; set; }


    }
}
