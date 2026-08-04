namespace PaymentSystem.Application.Events
{
    public record PaymentProcessEvent(string TraceId, Guid PaymentId);
}
