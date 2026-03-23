using Microsoft.EntityFrameworkCore;
using Mini_E_Commerce.Models;

namespace Mini_E_Commerce.Repository
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly AppDbContext _context;
        public OrderItemRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<OrderItem>> GetAllOrderItemsAsync()
        {
            return await _context.OrderItems
            .Include(o => o.Order)
            .Include(p => p.Product)
            .ToListAsync();
        }
        public async Task<OrderItem?> GetOrderItemByIdAsync(int OrderItemId)
        {
            return await _context.OrderItems.
                Include(oi => oi.Order).
                Include(oi => oi.Product).
                FirstOrDefaultAsync(oi => oi.Id == OrderItemId);
        }
        public async Task<IEnumerable<OrderItem>> GetOrderItemByOrderIdAsync(int OrderId)
        {
            return await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == OrderId)
                .ToListAsync();
        }
        public async Task<IEnumerable<OrderItem>> GetOrderItemByProductIdAsync(int ProductId)
        {
            return await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => oi.ProductId == ProductId)
                .ToListAsync();
        }
        public async Task<OrderItem> CreateOrderItemAysnc(OrderItem item)
        {
            await _context.OrderItems.AddAsync(item);
            await _context.SaveChangesAsync();
            return item;
        }
        public async Task<OrderItem> UpdateOrderItemAsync(OrderItem item)
        {
            _context.OrderItems.Update(item);
            await _context.SaveChangesAsync();
            return item;
        }
        public async Task<bool> DeleteOrderItemAsync(int OrderItemId)
        {
            var item = await _context.OrderItems.FindAsync(OrderItemId);
            if (item is null) return false;

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
