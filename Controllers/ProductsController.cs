using Microsoft.AspNetCore.Mvc;
using WebGenericRepository.Models;
using WebGenericRepository.Repositories.Interfaces;

namespace WebGenericRepository.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productRepository.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product product)
        {
            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product product)
        {
            if (id != product.Id)
                return BadRequest("L'ID du produit ne correspond pas.");

            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
                return NotFound($"Produit avec l'ID {id} non trouvé.");

            // Mise à jour des propriétés
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;

            await _productRepository.UpdateAsync(existingProduct);
            await _productRepository.SaveChangesAsync();
            return Ok(existingProduct);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound($"Produit avec l'ID {id} non trouvé.");

            await _productRepository.DeleteAsync(product);
            await _productRepository.SaveChangesAsync();

            return Ok($"Produit '{product.Name}' supprimé avec succès.");
        }

        [HttpGet("instock")]
        public async Task<IActionResult> GetInStockProducts()
        {
            var products = await _productRepository.GetInStockAsync();
            return Ok(products);
        }
    }
}