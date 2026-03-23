namespace Mini_E_Commerce.DTO
{
    public class OrderItemDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalItemPrice => Quantity * UnitPrice;
    }
}
