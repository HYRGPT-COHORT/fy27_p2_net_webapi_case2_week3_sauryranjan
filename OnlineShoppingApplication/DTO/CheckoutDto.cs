using System.ComponentModel.DataAnnotations;
namespace OnlineShoppingApplication.DTO
{
    public interface CheckoutDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public string PaymentMethod { get; set; }
    }
}
