namespace Mini_E_Commerce.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        // Every Category Have one or more Porduct  Then ICollection IS Required 
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

}
