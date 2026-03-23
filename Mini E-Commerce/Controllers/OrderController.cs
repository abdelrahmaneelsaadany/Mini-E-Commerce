using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_E_Commerce.DTO;
using Mini_E_Commerce.Service;
using System.Security.Claims;

namespace Mini_E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> GetAllOrdersAsync()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            if (orders == null) return NotFound();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = ("Admin"))]
        public async Task<IActionResult> GetOrderByIdAsync(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpGet("my-orders")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetOrdersByUserId()
        {
            var userIdClaim = User.FindFirst("UserId")
                         ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);

            var orders = await _orderService.GetOrderByUserIdAsync(userId);
            if (orders == null) return NotFound();
            return Ok(orders);
        }

        [HttpPost]
        [Authorize(Roles = "User,Admin")]

        public async Task<IActionResult> CreateOrderAsync([FromBody] CreateOrderDto dto)
        {
            var userIdClaim = User.FindFirst("UserId")
                         ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);

            var order = await _orderService.CreateOrderAsync(userId, dto);

            if (order == null) return NotFound();

            return Ok(order);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteOrderAsync(int id)
        {
            var order = await _orderService.DeleteOrderAsync(id);

            return Ok("Order Is Deleted");
        }

    }
}
