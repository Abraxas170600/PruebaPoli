using System;
using System.Globalization;

namespace PoliTest.DirectCosting
{
    public static class NumberUtils
    {
        private static readonly CultureInfo EsCo = new("es-CO");
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static bool TryParseDecimal(string raw, out decimal value)
        {
            raw = (raw ?? string.Empty).Trim();

            var style = NumberStyles.Number | NumberStyles.AllowCurrencySymbol;

            if (decimal.TryParse(raw, style, EsCo, out value)) return true;

            if (decimal.TryParse(raw, style, Inv, out value)) return true;

            raw = raw.Replace(" ", "").Replace("$", "");
            raw = raw.Replace(".", "").Replace(",", ".");
            return decimal.TryParse(raw, style, Inv, out value);
        }

        public static decimal RoundMoney(decimal v, int decimals)
            => decimal.Round(v, decimals, MidpointRounding.AwayFromZero);

        public static bool NearlyEqual(decimal a, decimal b, decimal tolerance)
            => Math.Abs(a - b) <= tolerance;

        public static string ToCop(decimal v, int decimals)
        {
            var rounded = RoundMoney(v, decimals);
            return rounded.ToString("C" + decimals, EsCo);
        }
    }
}
