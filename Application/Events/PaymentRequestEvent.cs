using PaymentSystem.Application.dto;

namespace PaymentSystem.Application.Events
{
    public record PaymentRequestEvent(
        string TraceId, 
        Guid PaymentRequestId, 
        DateTime RequestedAt,
        PaymentRequestDto PaymentRequestDto);

}
