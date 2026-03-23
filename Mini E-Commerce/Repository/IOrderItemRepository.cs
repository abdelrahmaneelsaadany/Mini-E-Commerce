using Mini_E_Commerce.Models;

namespace Mini_E_Commerce.Repository
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetAllOrderItemsAsync();
        Task<OrderItem?> GetOrderItemByIdAsync(int OrderItemId);
        Task<IEnumerable<OrderItem>> GetOrderItemByOrderIdAsync(int OrderId);
        Task<IEnumerable<OrderItem>> GetOrderItemByProductIdAsync(int ProductId);
        Task<OrderItem> CreateOrderItemAysnc(OrderItem item);
        Task<OrderItem> UpdateOrderItemAsync(OrderItem item);
        Task<bool> DeleteOrderItemAsync(int OrderItemId);
    }
}
