using Microsoft.EntityFrameworkCore;
using OnlineShoppingApplication.Data;
using OnlineShoppingApplication.Models;
namespace OnlineShoppingApplication.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<Product> GetAllProducts()
        {
            return _context.Products
                .Include(p => p.Category)
                .ToList();
        }
        public Product GetProductById(int productId)
        {
            return _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == productId);
        }
        public List<Product> SearchProducts(string searchTerm)
        {
            return _context.Products
                .Include(p => p.Category)
                .Where(p => p.ProductName.Contains(searchTerm) || p.Category.CategoryName.Contains(searchTerm))
                .ToList();
        }

    }
}
