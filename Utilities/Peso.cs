using System.Globalization;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class Peso
    {
        internal const string Symbol = "₱";
        internal static readonly CultureInfo Culture = CreateCulture();

        private static CultureInfo CreateCulture()
        {
            var culture = new CultureInfo("en-PH", useUserOverride: false);
            culture.NumberFormat.CurrencySymbol = Symbol;
            return CultureInfo.ReadOnly(culture);
        }
    }
}
