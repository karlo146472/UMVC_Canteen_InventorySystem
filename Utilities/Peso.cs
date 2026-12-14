using System.Globalization;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class Peso
    {
        internal const string Symbol = "₱";
        internal static readonly CultureInfo Culture = CreateCulture();

        internal const decimal MaxProductPrice = 999999999999.99m;

        internal static bool IsValidProductPrice(decimal amount) =>
            amount >= 0m && amount <= MaxProductPrice && decimal.Round(amount, 2) == amount;

        internal static bool TryParseProductPrice(string value, out decimal amount) =>
            decimal.TryParse(value, NumberStyles.Currency, Culture, out amount) && IsValidProductPrice(amount);

        private static CultureInfo CreateCulture()
        {
            var culture = new CultureInfo("en-PH", useUserOverride: false);
            culture.NumberFormat.CurrencySymbol = Symbol;
            return CultureInfo.ReadOnly(culture);
        }
    }
}
