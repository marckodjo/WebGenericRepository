using WebGenericRepository.Models;

namespace WebGenericRepository.Repositories.Interfaces
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        //Task<IEnumerable<Product>> GetAllProduct();
        //Task<Product?> GetProductById(int id);
        //Task AddAsync(Product product);
        //Task UpdateAsync(Product product);
        //Task DeleteAsync(Product product);
        //Task SaveChangesAsync();

        Task<IEnumerable<Product>> GetInStockAsync();
    }
}