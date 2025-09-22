using Microsoft.AspNetCore.Mvc;
using WebGenericRepository.Models;
using WebGenericRepository.Repositories.Interfaces;

namespace WebGenericRepository.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //var categories = await _categoryRepository.GetAllCategories();
            var categories = await _categoryRepository.GetAllAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            //var category = await _categoryRepository.GetCategoryById(id);
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category category)
        {
            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            if (id != category.Id)
                return BadRequest("L'ID de la catégorie ne correspond pas.");

            var existingCategory = await _categoryRepository.GetByIdAsync(id);
            //var existingCategory = await _categoryRepository.GetCategoryById(id);
            if (existingCategory == null)
                return NotFound($"Catégorie avec l'ID {id} non trouvée.");

            // Mise à jour des propriétés
            existingCategory.Name = category.Name;

            await _categoryRepository.UpdateAsync(existingCategory);
            await _categoryRepository.SaveChangesAsync();
            return Ok(existingCategory);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var category = await _categoryRepository.GetCategoryById(id);
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound($"Catégorie avec l'ID {id} non trouvée.");

            await _categoryRepository.DeleteAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return Ok($"Catégorie '{category.Name}' supprimée avec succès.");
        }
    }
}