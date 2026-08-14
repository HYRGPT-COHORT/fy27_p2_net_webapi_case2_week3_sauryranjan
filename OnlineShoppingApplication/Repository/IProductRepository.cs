using OnlineShoppingApplication.Models;
namespace OnlineShoppingApplication.Repository
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();

        Product GetProductById(int productId);
        
        List<Product> SearchProducts(string searchTerm);
    }
}
