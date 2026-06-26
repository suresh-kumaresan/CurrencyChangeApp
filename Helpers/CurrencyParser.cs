using System;
using System.Collections.Generic;
using System.Text;

namespace CurrencyChangeApp.Helpers
{
    public static class CurrencyParser
    {
        public static bool TryParseAmount(
            string input,
            out int pence)
        {
            pence = 0;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            input = input.Trim()
                         .Replace("£", "");

            if (!decimal.TryParse(
                input,
                out decimal amount))
            {
                return false;
            }

            if (amount < 0)
                return false;

            pence =
                (int)(amount * 100);

            return true;
        }

    }
}
