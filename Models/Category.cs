namespace WebGenericRepository.Models
{
    public class Category : BaseClass
    {
        //public int Id { get; set; }
        //public string Name { get; set; } = string.Empty;
        
        // Navigation property - une catégorie peut avoir plusieurs produits
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}