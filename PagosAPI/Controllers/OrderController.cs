using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PagosAPI.Model;
using PagosAPI.Services;

namespace PagosAPI.Controllers
{
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;
        public OrderController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("order")]
        public async Task<ActionResult> Index(string orderId)
        {
            try
            {
                var response = await _orderService.GetOrders(orderId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
            
        }

        [HttpPost("order")]
        public async Task<ActionResult> Create([FromBody] Order request)
        {
            try
            {
                var response = await _orderService.PostOrder(request);

                return Ok(response);
            }
            catch (Exception ex )
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("cancel")]
        public async Task<ActionResult> Cancel(string orderId, string provider)
        {
            try
            {
                await _orderService.CancelOrder(orderId, provider);

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("pay")]
        public async Task<ActionResult> Pay(string orderId, string provider)
        {
            try
            {
                await _orderService.PayOrder(orderId, provider);

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


    }
}
