namespace Mini_E_Commerce.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public decimal TotalPrice { get; set; }

        // Every Order Have One or more OrderItmes(Milk , Cheese , ....) Then ICollection Is Required 
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();  // Note Here We make initial ICollection here when use this model it's intail automaticlly 
    }

}
