namespace WebGenericRepository.Models
{
    public class Product : BaseClass
    {
        //public int Id { get; set; }
        //public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        
        // Foreign key - un produit appartient à une catégorie
        public int CategoryId { get; set; }
        
        // Navigation property
        public virtual Category Category { get; set; } = null!;
    }
}