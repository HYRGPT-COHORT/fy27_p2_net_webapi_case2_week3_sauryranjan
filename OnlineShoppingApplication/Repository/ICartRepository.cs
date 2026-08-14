using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Repository
{
    public interface ICartRepository
    {
        List<CartItem> GetCartByUserId(int userId);

        CartItem GetCartItem(int userId, int productId);

        CartItem GetCartItemById (int cartItemId);

        CartItem AddCartItem(CartItem cartItem);

        CartItem UpdateCartItem(CartItem cartItem);

        bool DeleteCartItem(int cartItemId);
    }
}
