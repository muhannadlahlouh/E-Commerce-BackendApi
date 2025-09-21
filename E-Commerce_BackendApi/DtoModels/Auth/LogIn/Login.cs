using System.ComponentModel.DataAnnotations;

namespace E_Commerce_BackendApi.DtoModels.Auth.LogIn
{
    public class Login
    {
        [Required(ErrorMessage = "Email is Required")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        public string? Password { get; set; }

    }
}
