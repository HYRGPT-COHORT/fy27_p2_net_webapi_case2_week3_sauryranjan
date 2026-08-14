using Microsoft.EntityFrameworkCore.Update.Internal;
using OnlineShoppingApplication.DTO;
using OnlineShoppingApplication.Models;
using OnlineShoppingApplication.Repository;

namespace OnlineShoppingApplication.Service
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartService(ICartRepository cartRepository, IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public List<CartItem> GetCart(int userId)
        {
            return _cartRepository.GetCartByUserId(userId);
        }
        public CartItem AddToCart(AddCartItemDto dto)
        {

            Product product = _productRepository.GetProductById(dto.ProductId);

            if (product == null)
            {
                throw new Exception("Product Not Found");
            }

            if (dto.Quantity > product.AvailableQuantity)
            {
                throw new Exception("Requested quantity is not available");
            }


            CartItem existingItem =
                _cartRepository.GetCartItem(
                    dto.UserId,
                    dto.ProductId);
            if (existingItem != null)
            {
                int newQuantity = existingItem.Quantity + dto.Quantity;

                if (newQuantity > product.AvailableQuantity)
                {
                    throw new Exception("Requested quantity exceeds available quantity");
                }


                existingItem.Quantity = newQuantity;
                return _cartRepository.UpdateCartItem(existingItem);
            }

            CartItem cartItem = new CartItem
            {
                UserId = dto.UserId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity

            };
            return _cartRepository.AddCartItem(cartItem);
        }

        public CartItem UpdateCart(int cartItemId, UpdateCartItemDto dto)
        {
            CartItem existingItem = _cartRepository.GetCartItemById(cartItemId);
            if (existingItem == null)
            {
                throw new Exception("Cart item not found");
            }

            Product product = _productRepository.GetProductById(existingItem.ProductId);
            if (dto.Quantity > product.AvailableQuantity)
            {
                throw new Exception("Requested quantity is not available");
            }

            existingItem.Quantity = dto.Quantity;
            return _cartRepository.UpdateCartItem(existingItem);

        

        }
        public void RemoveFromCart(int cartItemid)
        {
            bool deleted =
                _cartRepository.DeleteCartItem(cartItemid);
            if (!deleted)
            {
                throw new Exception("Cart item not found");
            }
        }
        public decimal GetCartTotal(int userid)
        {
            var cartitems = _cartRepository.GetCartByUserId(userid);
            return cartitems.Sum(cartitems => cartitems.Product.Price * cartitems.Quantity);
        }
    }
}

