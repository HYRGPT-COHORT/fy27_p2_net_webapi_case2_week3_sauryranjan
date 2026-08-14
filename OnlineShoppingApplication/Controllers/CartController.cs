using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApplication.DTO;
using OnlineShoppingApplication.Service;

namespace OnlineShoppingApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }   

        [HttpGet("{userId}")]
        public IActionResult GetCart(int userId)
        {
            var cart = _cartService.GetCart(userId);
            return Ok(cart);
        }

        [HttpPost("add")]
        public IActionResult AddToCart([FromBody] AddCartItemDto dto)
        {
            var item = _cartService.AddToCart(dto);
            return Ok(item);
        }

        [HttpPut("{cartItemId}")]
        public IActionResult UpdateCart(int cartItemId, [FromBody] UpdateCartItemDto dto)
        {
            var updated = _cartService.UpdateCart(cartItemId, dto);
            return Ok(updated);
        }

        [HttpDelete("{cartItemId}")]
        public IActionResult RemoveFromCart(int cartItemId)
        {
            _cartService.RemoveFromCart(cartItemId);
            return Ok(new
            {
                message = "Cart item removed successfully"
            });
        }

        [HttpGet("{userId}/total")]
        public IActionResult GetCartTotal(int userId)
        {
            decimal total = _cartService.GetCartTotal(userId);

            return Ok(new
            {
                total = total
            });
        }
    }
}
