using System.ComponentModel.DataAnnotations;
namespace OnlineShoppingApplication.DTO
{
    public class UserLoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
