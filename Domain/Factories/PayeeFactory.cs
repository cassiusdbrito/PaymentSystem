using PaymentSystem.Application.dto;
using PaymentSystem.Domain.Entities;
using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Factories
{
    public class PayeeFactory
    {
        public Payee Create(PaymentRequestDto dto)
        {
            return new Payee(dto.PayeeName, dto.PayeeDocument, new Email(dto.PayeeDocument));
        }
    }
}
