namespace PaymentSystem.Domain.Validators
{
    public static class EmailValidator
    {
        public static bool IsValidEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            int arrobaIndex = value.IndexOf('@');

            if (arrobaIndex <= 0 || arrobaIndex == value.Length - 1 || value.Count(c => c == '@') != 1)
                return false;

            string domain = value.Substring(arrobaIndex + 1);

            int dotIndex = domain.IndexOf('.');

            if (dotIndex <= 0 || dotIndex == domain.Length - 1)
                return false;

            if (value.Contains(" ") || value.Contains("..") || value.StartsWith(".") || value.EndsWith("."))
                return false;

            return true;
        }
    }
}
