using WebGenericRepository.Models;

namespace WebGenericRepository.Repositories.Interfaces
{
    public interface IBaseRepository<T> where T : BaseClass
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChangesAsync();
    }
}
