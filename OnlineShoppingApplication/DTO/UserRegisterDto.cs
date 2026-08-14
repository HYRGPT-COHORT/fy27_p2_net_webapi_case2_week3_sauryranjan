using System.ComponentModel.DataAnnotations;
namespace OnlineShoppingApplication.DTO
{
    public class UserRegisterDto
    {
        [Required]
        [StringLength(100,MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Required]
        [Phone]
        public string Mobile { get; set; }
    }

}
