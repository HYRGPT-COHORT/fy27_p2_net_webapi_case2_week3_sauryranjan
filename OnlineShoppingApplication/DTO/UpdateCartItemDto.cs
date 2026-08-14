using System.ComponentModel.DataAnnotations;
namespace OnlineShoppingApplication.DTO
{
    public class UpdateCartItemDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
