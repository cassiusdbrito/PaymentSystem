namespace PaymentSystem.Application.Errors
{
    public class InvalidEmailError : ApplicationException
    {
        public InvalidEmailError(string email) : base($"The email '{email}' is invalid.")
        {
        }
    }
}
