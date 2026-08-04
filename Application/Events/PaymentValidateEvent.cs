using PaymentSystem.Domain.Entities;
using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Application.Events
{
    public record PaymentValidateEvent(
        string TraceId, 
        Guid PaymentId, 
        DateTime RequestedAt, 
        Payee Payee, 
        PayingAgent PayingAgent, 
        double Amount);
}
