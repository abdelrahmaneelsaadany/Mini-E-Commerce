namespace Mini_E_Commerce.Models
{
    public class OrderItem
    {
        public int Id { get; set; }


        // Ever OrderItem (Milke , Cheese , ... ) Hase One Order 
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        // Every OrderItem Has One Prdouct 
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }

}
