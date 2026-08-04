using Microsoft.AspNetCore.Mvc;
using PaymentSystem.Application.dto;
using PaymentSystem.Application.Events;
using PaymentSystem.Application.Queues;
using PaymentSystem.Application.Workers;
using PaymentSystem.Domain.Factories;
using PaymentSystem.Syntatic.Activities;
using System.Diagnostics;

namespace PaymentSystem.Application.Api
{
    [Route("api/payment")]
    public class PaymentController(PaymentRequestService service, PaymentRequestQueue queue) : ControllerBase
    {
        [HttpPost("request")]
        public async Task<IActionResult> RequestPayment([FromBody] PaymentRequestDto request)
        {
            await queue.EnqueueAsync(
                new PaymentRequestEvent(
                    Activity.Current.TraceId.ToString(), 
                    Guid.NewGuid(),
                    DateTime.Now,
                    request)
                );

            await service.ExecuteAsync();

            return Ok(Activity.Current.TraceId.ToString());
        }
    }
}
