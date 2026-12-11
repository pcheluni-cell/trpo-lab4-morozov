using System;
using System.Linq;

namespace RideActionCoreMorozov
{
    public static class RepairCalculatorMorozov
    {
        public static decimal CalculateTotal(decimal serviceCost, decimal partPrice, int quantity)
        {
            if (serviceCost < 0)
                throw new ArgumentOutOfRangeException(nameof(serviceCost));
            if (partPrice < 0)
                throw new ArgumentOutOfRangeException(nameof(partPrice));
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(nameof(quantity));

            return serviceCost + partPrice * quantity;
        }

        public static string NormalizePhone(string rawPhone)
        {
            if (string.IsNullOrWhiteSpace(rawPhone))
                throw new FormatException("Телефон не задан.");

            string digits = new string(rawPhone.Where(char.IsDigit).ToArray());

            if (digits.Length == 10)
                digits = "7" + digits;
            else if (digits.Length == 11 && digits[0] == '8')
                digits = "7" + digits.Substring(1);

            if (digits.Length != 11 || digits[0] != '7')
                throw new FormatException("Номер должен содержать 11 цифр и начинаться с 7 или 8.");

            return "+" + digits;
        }
    }
}
