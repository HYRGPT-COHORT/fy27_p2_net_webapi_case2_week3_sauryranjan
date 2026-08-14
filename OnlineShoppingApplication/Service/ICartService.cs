using OnlineShoppingApplication.DTO;
using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Service
{
    public interface ICartService
    {
        List<CartItem> GetCart(int userid);
        CartItem AddToCart(AddCartItemDto dto);
        CartItem UpdateCart(int cartItemid, UpdateCartItemDto dto);
        void RemoveFromCart(int cartItemid);
        decimal GetCartTotal(int userid);
    }
}
