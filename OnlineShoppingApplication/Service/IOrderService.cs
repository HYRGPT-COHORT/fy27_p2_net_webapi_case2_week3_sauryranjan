using OnlineShoppingApplication.DTO;
namespace OnlineShoppingApplication.Service
{
    public interface IOrderService
    {
        OrderResponseDto Checkout(CheckoutDto dto);

        List<OrderResponseDto> GetOrderHistory(int userId);

        OrderResponseDto GetOrderDetails(int orderId);
    }
}
