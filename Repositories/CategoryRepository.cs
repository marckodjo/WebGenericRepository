using Microsoft.EntityFrameworkCore;
using WebGenericRepository.Data;
using WebGenericRepository.Models;
using WebGenericRepository.Repositories.Interfaces;

namespace WebGenericRepository.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        //private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context): base(context) { }
        //{
        //    _context = context;
        //}

        //public async Task UpdateAsync(Category category)
        //{
        //    _context.Categories.Update(category);
        //}

        //public async Task<bool> ExistsAsync(int id)
        //{
        //    return await _context.Categories.AnyAsync(c => c.Id == id);
        //}

        //public async Task<IEnumerable<Category>> GetAllCategories()
        //{
        //    return await _context.Categories.ToListAsync();
        //}

        //public async Task<Category?> GetCategoryById(int id)
        //{
        //    return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        //}

        //public async Task AddAsync(Category category)
        //{
        //   await _context.Categories.AddAsync(category);
        //}

        //public async Task DeleteAsync(Category category)
        //{
        //   _context.Categories.Remove(category);
        //}

        //public async Task SaveChangesAsync()
        //{
        //    await _context.SaveChangesAsync();
        //}
    }
}