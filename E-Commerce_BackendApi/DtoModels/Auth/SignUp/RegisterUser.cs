using System.ComponentModel.DataAnnotations;

namespace E_Commerce_BackendApi.DtoModels.Auth.SignUp
{
    public class RegisterUser
    {
        [Required(ErrorMessage = "User Name is Required")]
        public string? UserName { get; set; }
        [Required(ErrorMessage = "Email is Required")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Password is Required")]
        public string? Password { get; set; }
        [Required(ErrorMessage = "Role is Required")]
        public string? Role { get; set; }
    }
}
