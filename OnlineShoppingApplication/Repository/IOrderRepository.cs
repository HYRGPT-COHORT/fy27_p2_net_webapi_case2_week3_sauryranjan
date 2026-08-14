using OnlineShoppingApplication.Models;
namespace OnlineShoppingApplication.Repository
{
    public interface IOrderRepository
    {
        Order CreateOrder (Order order);
        List<Order> GetOrdersByUserId(int userId);

        Order GetOrderById(int orderId);

        void SaveChanges();
        
    }
}
