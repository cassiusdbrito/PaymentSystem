namespace PaymentSystem.Application.dto
{
    public record PaymentRequestDto(
        double Amount, 
        string PayingAgentName, 
        string PayeeName, 
        string PayingAgentDocument, 
        string PayeeDocument,
        string PayingAgentEmail,
        string PayeeEmail);
}
 