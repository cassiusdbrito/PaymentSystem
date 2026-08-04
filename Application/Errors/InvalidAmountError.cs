namespace PaymentSystem.Application.Errors
{
    public class InvalidAmountError : ApplicationException
    {
        public InvalidAmountError() : base("Amount should be greater than 0")
        {
        }
    }
}
