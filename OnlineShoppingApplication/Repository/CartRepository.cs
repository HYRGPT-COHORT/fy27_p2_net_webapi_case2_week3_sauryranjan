using Microsoft.EntityFrameworkCore;
using OnlineShoppingApplication.Data;
using OnlineShoppingApplication.Models; 

namespace OnlineShoppingApplication.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CartItem> GetCartByUserId(int userId)
        {
            return _context.CartItems
                .Include(c => c.Product)
                .ThenInclude(p => p.Category)
                .Where(c => c.UserId == userId)
                .ToList();
        }

        public CartItem GetCartItem(int userId, int productId)
        {
            return _context.CartItems
                .FirstOrDefault(c =>
                c.UserId == userId &&
                c.ProductId == productId);
        }

        public CartItem GetCartItemById(int cartItemId)
        {
            return _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefault(c => c.CartItemId == cartItemId);
        }

        public CartItem AddCartItem(CartItem cartItem)
        {
            _context.CartItems.Add(cartItem);
            _context.SaveChanges();
            return cartItem;
        }

        public CartItem UpdateCartItem(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
            _context.SaveChanges();
            return cartItem;
        }

        public bool DeleteCartItem  (int cartItemId)
        {
           CartItem item = _context.CartItems.FirstOrDefault(c => c.CartItemId == cartItemId);
            if (item == null)
            {
                return false;
            }
            _context.CartItems.Remove(item);
            _context.SaveChanges();
            return true;
            
            
                
            
        }
    }
}
