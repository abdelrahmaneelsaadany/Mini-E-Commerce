using Mini_E_Commerce.DTO;
using Mini_E_Commerce.Models;
using Mini_E_Commerce.Repository;

namespace Mini_E_Commerce.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var ordersFromDB = await _orderRepository.GetAllOrdersAsync();

            return ordersFromDB.Select(x => new OrderDto
            {
                Id = x.Id,
                OrderDate = x.OrderDate,
                Items = x.Items.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                }).ToList(),

                TotalPrice = x.TotalPrice,
            }).ToList();
        }
        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var orderFromDB = await _orderRepository.GetOrderByIdAsync(id);
            if (orderFromDB is null) return null;

            return new OrderDto
            {
                Id = orderFromDB.Id,
                OrderDate = orderFromDB.OrderDate,
                Items = orderFromDB.Items.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,

                }).ToList(),
                TotalPrice = orderFromDB.TotalPrice,
            };
        }
        public async Task<IEnumerable<OrderDto>?> GetOrderByUserIdAsync(int userId)
        {
            var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);
            if (orders is null) return null;

            return orders.Select(x => new OrderDto
            {
                Id = x.Id,
                OrderDate = x.OrderDate,
                TotalPrice = x.TotalPrice,
                Items = x.Items.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,

                }).ToList()
            }).ToList();
        }
        public async Task<OrderDto> CreateOrderAsync(int UserId, CreateOrderDto orderDto)
        {
            if (orderDto == null || !orderDto.Items.Any())
                throw new Exception("Order must contain at least one product");

            var order = new Order
            {
                UserId = UserId,
                Items = new List<OrderItem>()
            };

            foreach (var item in orderDto.Items)
            {
                var product = await _productRepository.GetProductByIdAsync(item.ProductId);
                if (product is null) throw new Exception("Invalid Product");

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };
                order.Items.Add(orderItem);
            }

            order.TotalPrice = order.Items.Sum(oi => oi.UnitPrice * oi.Quantity);
            var createdOrder = await _orderRepository.CreateOrderAsync(order);

            return new OrderDto
            {
                Id = createdOrder.Id,
                OrderDate = createdOrder.OrderDate,
                Items = createdOrder.Items.Select(x => new OrderItemDto
                {
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    ProductName = x.Product.Name
                }).ToList(),
                TotalPrice = createdOrder.TotalPrice,
            };
        }
        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _orderRepository.GetOrderByIdAsync(id);
            if (order is null) return false;

            await _orderRepository.DeleteOrderAsync(id);
            return true;
        }
    }
}
