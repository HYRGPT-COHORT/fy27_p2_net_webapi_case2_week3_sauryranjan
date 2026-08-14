
using OnlineShoppingApplication.DTO;
using OnlineShoppingApplication.Models;
using OnlineShoppingApplication.Repository;
namespace OnlineShoppingApplication.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;


        public OrderService(
            IOrderRepository orderRepository, 
            ICartRepository cartRepository,
            IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }
        public OrderResponseDto Checkout(CheckoutDto dto)
        {
            if (dto.PaymentMethod != "Credit Card" && dto.PaymentMethod != "Cash on Delivery.")
            {
                throw new Exception("Payment method must be Credit Card or Cash on Delivery.");
            }
            var cartItems = _cartRepository.GetCartByUserId(dto.UserId);
            if(cartItems == null || cartItems.Count == 0)
            {
                throw new Exception("Cart is Empty.");
            }

            foreach (var cartItem in cartItems)
            {
                Product product = _productRepository.GetProductById(cartItem.ProductId);
                if (product == null)
                {
                    throw new Exception("Product not Found");
                }
                if(cartItem.Quantity > product.AvailableQuantity)
                {
                    throw new Exception($"Insufficient stock for {product.ProductName}.");

                }
            }

            Order order = new Order
            {
                UserID = dto.UserId,
                OrderDate = DateTime.Now,
                PaymentMethod = dto.PaymentMethod,
                OrderDetails = new List<OrderDetail>()
            };

            foreach (var cartItem in cartItems)
            {
                Product product = _productRepository.GetProductById(cartItem.ProductId);
                OrderDetail detail = new OrderDetail
                {
                    ProductID = product.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = product.Price
                };
                order.OrderDetails.Add(detail);

                product.AvailableQuantity -= cartItem.Quantity;
            }

            Order savedOrder = _orderRepository.CreateOrder(order);

            foreach (var cartItem in cartItems)
            {
                _cartRepository.DeleteCartItem(cartItem.CartItemId);
            }
            return ConvertToDto(savedOrder);


        }
        public List<OrderResponseDto> GetOrderHistory(int userId)
        {
            var orders = _orderRepository.GetOrdersByUserId(userId);
            return orders.Select(ConvertToDto).ToList();
        }

        public OrderResponseDto GetOrderDetails(int orderId)
        {
            var order = _orderRepository.GetOrderById(orderId);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            return ConvertToDto(order);

        }

        private OrderResponseDto ConvertToDto(Order order)
        {
            var items = order.OrderDetails.Select(detail =>
                new DTO.OrderItemDto
                {
                    ProductId = detail.ProductID,
                    ProductName = detail.Product.ProductName,
                    Quantity = detail.Quantity,
                    Price = detail.Price,
                    Total = detail.Price * detail.Quantity
                }).ToList();

            return new OrderResponseDto
            {
                OrderId = order.OrderID,
                UserId = order.UserID,
                OrderDate = order.OrderDate,
                PaymentMethod = order.PaymentMethod,
                TotalAmount = items.Sum(items => items.Total),
                Items = items,

            };
        }

        //OrderResponseDto IOrderService.Checkout(CheckoutDto dto)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
