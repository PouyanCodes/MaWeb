
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MaWeb.Application.DTOs.Shop;
using Microsoft.AspNetCore.Authorization;
using MaWeb.Application.Features.Shop.Requests.Queries;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController : Controller
    {
        private readonly IMediator _mediator;

        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<ActionResult<List<OrderDTO>>> GetOrders()
        {
            var orders = await _mediator.Send(new GetOrdersRequest { });
            return Ok(orders);
        }


        [Authorize]
        [HttpGet("paid")]      
        public async Task<ActionResult<List<OrderDTO>>> GetPaidOrders()
        {
            var paidOrders = await _mediator.Send(new GetPaidOrdersRequest { });
            return Ok(paidOrders);
        }

        
        [Authorize]
        [HttpGet("{orderId}/details")]
        public async Task<ActionResult<List<OrderDetailDTO>>> GetOrderDetails(int orderId)
        {
            var orderDetails = await _mediator.Send(new GetOrderDetailsRequest { orderId = orderId });
            return Ok(orderDetails);
        }


        [Authorize]
        [HttpPost]
        public async Task<ActionResult<int>> Post([FromBody] CreateOrderDTO orderDTO)
        {
            var response = await _mediator.Send(new CreateOrderCommand { CreateOrdertDTO = orderDTO });
            return Ok(response);
        }


        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] EditOrderDTO orderDTO)
        {
            await _mediator.Send(new EditOrderCommand { EditOrderDTO = orderDTO });
            return NoContent();
        }

     
        [Authorize]
        [HttpPost("{orderId}/details")]
        public async Task<ActionResult> AddOrderDetailsToOrder(int orderId, [FromBody] List<OrderDetailDTO> orderDetailsDTO)
        {
            await _mediator.Send(new AddOrderDetailsToOrderCommand
            {
                OrderId = orderId,
                OrderDetailDTOs = orderDetailsDTO
            });

            return NoContent();
        }


        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteOrderByIdCommand { Id = id });
            return NoContent();
        }


        [Authorize]
        [HttpDelete("details/{id}")]
        public async Task<ActionResult> DeleteOrderDetail(int id)
        {
            await _mediator.Send(new DeleteOrderDetailByIdCommand { Id = id });
            return NoContent();
        }


        [Authorize]
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> ExistsById(int id)
        {
            var response = await _mediator.Send(new OrderExistsByIdRequest { Id = id });
            return Ok(response);
        }
    }
}
