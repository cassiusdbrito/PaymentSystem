using PaymentSystem.Application.dto;
using PaymentSystem.Domain.Entities;
using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Factories
{
    public class PayingAgentFactory
    {
        public PayingAgent Create(PaymentRequestDto dto)
        {
            return new PayingAgent(
                    dto.PayingAgentName,
                    dto.PayingAgentDocument,
                    new Email(dto.PayingAgentDocument)
                );
        }
    }
}
