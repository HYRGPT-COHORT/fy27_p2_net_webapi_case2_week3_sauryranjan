using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApplication.DTO;
using OnlineShoppingApplication.Service;

namespace OnlineShoppingApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController (IOrderService orderService)
        {
            _orderService = orderService;
        }
        [HttpPost("checkout")]
        public IActionResult Checkout(CheckoutDto dto)
        {
            var order = _orderService.Checkout(dto);
            return Ok(order);

        }
        [HttpGet("history/{userid}")]
        public IActionResult GetOrderHistory(int userid)
        {
            var orders = _orderService.GetOrderHistory(userid);
            return Ok(orders);
        }

        [HttpGet("{orderId}")]
        public IActionResult GetOrderDetails(int orderId)
        {
            var order = _orderService.GetOrderDetails(orderId);
            return Ok(order);
        }
    }
}

