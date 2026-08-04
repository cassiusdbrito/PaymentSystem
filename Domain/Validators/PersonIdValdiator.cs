using System.Text.RegularExpressions;

namespace PaymentSystem.Domain.Validators
{
    public static class PersonIdValidator
    {
        public static bool ValidId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;

            return ValidCpf(id) || ValidCnpj(id) || ValidRg(id);
        }

        private static bool ValidCpf(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            cpf = OnlyDigits(cpf);

            if (cpf.Length != 11)
                return false;

            if (IsAllSameDigit(cpf))
                return false;

            var digits = cpf.Select(c => c - '0').ToArray();

            int firstCheck = CalculateCpfCheckDigit(digits, 9);
            if (firstCheck != digits[9])
                return false;

            int secondCheck = CalculateCpfCheckDigit(digits, 10);
            if (secondCheck != digits[10])
                return false;

            return true;
        }

        private static bool ValidCnpj(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return false;

            cnpj = OnlyDigits(cnpj);

            if (cnpj.Length != 14)
                return false;

            if (IsAllSameDigit(cnpj))
                return false;

            var digits = cnpj.Select(c => c - '0').ToArray();

            int firstCheck = CalculateCnpjCheckDigit(digits, 12);
            if (firstCheck != digits[12])
                return false;

            int secondCheck = CalculateCnpjCheckDigit(digits, 13);
            if (secondCheck != digits[13])
                return false;

            return true;
        }

        /// <summary>
        /// RG não possui um algoritmo de dígito verificador padronizado
        /// nacionalmente (cada estado define suas próprias regras de emissão).
        /// Esta validação verifica apenas se o formato é estruturalmente
        /// plausível: 5 a 9 dígitos, podendo terminar em "X" (usado por
        /// alguns estados, ex: SP, como dígito verificador alfanumérico).
        /// Para validação forte, é necessário integrar com a SSP do estado
        /// emissor.
        /// </summary>
        private static bool ValidRg(string rg)
        {
            if (string.IsNullOrWhiteSpace(rg))
                return false;

            var cleaned = Regex.Replace(rg, @"[.\-\s]", "").ToUpperInvariant();

            if (!Regex.IsMatch(cleaned, @"^\d{5,8}[0-9X]?$"))
                return false;

            return true;
        }

        private static int CalculateCpfCheckDigit(int[] digits, int length)
        {
            int sum = 0;
            int multiplier = length + 1;

            for (int i = 0; i < length; i++)
            {
                sum += digits[i] * multiplier;
                multiplier--;
            }

            int remainder = sum % 11;
            return remainder < 2 ? 0 : 11 - remainder;
        }

        private static int CalculateCnpjCheckDigit(int[] digits, int length)
        {
            int[] weights = length == 12
                ? new[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 }
                : new[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int sum = 0;
            for (int i = 0; i < length; i++)
                sum += digits[i] * weights[i];

            int remainder = sum % 11;
            return remainder < 2 ? 0 : 11 - remainder;
        }

        private static bool IsAllSameDigit(string value) => value.Distinct().Count() == 1;

        private static string OnlyDigits(string value) => Regex.Replace(value, @"\D", "");
    }
}