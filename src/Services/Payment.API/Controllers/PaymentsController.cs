using EventBus.Contracts.Events;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

namespace Payment.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(IPublishEndpoint publishEndpoint, ILogger<PaymentsController> logger)
        {
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequest request)
        {
            _logger.LogInformation("Processing payment for Order: {OrderId}, Amount: {Amount}", request.OrderId, request.Amount);

            // Simulate banking network delay/transaction validation
            await Task.Delay(500);

            var paymentId = Guid.NewGuid();

            // Broadcast integration event into RabbitMQ via MassTransit
            await _publishEndpoint.Publish<PaymentConfirmed>(new
            {
                OrderId = request.OrderId,
                PaymentId = paymentId,
                Amount = request.Amount,
                Status = "Success",
                ConfirmedAt = DateTime.UtcNow
            });

            _logger.LogInformation("Payment confirmed and published for Order: {OrderId}", request.OrderId);

            return Ok(new { PaymentId = paymentId, Status = "Success" });
        }
    }

    public record PaymentRequest(Guid OrderId, decimal Amount);
}
