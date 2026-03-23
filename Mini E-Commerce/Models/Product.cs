namespace Mini_E_Commerce.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        // Every Product has one Category  
        public Category Category { get; set; } = null!;
    }

}
