using Microsoft.EntityFrameworkCore;
using Mini_E_Commerce.Models;

namespace Mini_E_Commerce.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(i => i.Items)
                .ThenInclude(p => p.Product).ToListAsync();
        }
        public async Task<Order?> GetOrderByIdAsync(int OrderId)
        {
            return await _context.Orders
                .Include(i => i.Items)
                .ThenInclude(p => p.Product)
                .FirstOrDefaultAsync(o => o.Id == OrderId);
        }
        public async Task<IEnumerable<Order>?> GetOrdersByUserIdAsync(int userId)
        {
            return await _context.Orders
                .Include(i => i.Items)
                .ThenInclude(p => p.Product)
                .Where(o => o.UserId == userId)
                .ToListAsync();
        }
        public async Task<Order> CreateOrderAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<Order> UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<bool> DeleteOrderAsync(int OrderId)
        {
            var order = await _context.Orders.FindAsync(OrderId);

            if (order is null) return false;
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
