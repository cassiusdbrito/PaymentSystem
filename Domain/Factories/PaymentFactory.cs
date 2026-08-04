using PaymentSystem.Application.dto;
using PaymentSystem.Domain.Entities;
using PaymentSystem.Domain.Validators;
using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Factories
{
    public class PaymentFactory()
    {
        public Payment Create(PaymentRequestDto dto)
        {
            return new Payment
            (
                Status.InProgress(),
                dto.Amount,
                new PayingAgent(dto.PayingAgentName, dto.PayingAgentDocument, new Email(dto.PayingAgentDocument)),
                new Payee(dto.PayeeName, dto.PayeeDocument, new Email(dto.PayeeDocument))
            );
        }
    }
}
