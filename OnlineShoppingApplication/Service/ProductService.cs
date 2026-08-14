using OnlineShoppingApplication.Models;
using OnlineShoppingApplication.Models;
using OnlineShoppingApplication.Repository;

namespace OnlineShoppingApplication.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAllProducts();
        }
        public Product GetProductById(int productId)
        {
            Product product = _productRepository.GetProductById(productId);
            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            return product;
        }

        public List<Product> SearchProducts(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return _productRepository.GetAllProducts();
            }

            return _productRepository.SearchProducts(searchTerm);
        }
    }
}
