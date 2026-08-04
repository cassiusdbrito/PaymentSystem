namespace PaymentSystem.Application.Errors
{
    public class InvalidDocumentError : ApplicationException
    {
        public InvalidDocumentError(string document) : base($"The document {document} is invalid.")
        {
        }
    }
}
