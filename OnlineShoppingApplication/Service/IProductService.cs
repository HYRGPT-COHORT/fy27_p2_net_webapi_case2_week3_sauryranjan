using OnlineShoppingApplication.Models;
namespace OnlineShoppingApplication.Service
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        Product GetProductById(int productId);
        List<Product> SearchProducts(string searchTerm);
    }
}
