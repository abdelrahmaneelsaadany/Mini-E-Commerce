using Mini_E_Commerce.DTO;

namespace Mini_E_Commerce.Service
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<IEnumerable<OrderDto>?> GetOrderByUserIdAsync(int userId);
        Task<OrderDto> CreateOrderAsync(int UserId, CreateOrderDto orderDto);
        Task<bool> DeleteOrderAsync(int id);

    }
}
