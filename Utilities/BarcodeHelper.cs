using System;
using System.Collections.Generic;
using System.Linq;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class BarcodeHelper
    {
        internal const int MaxLength = 64;

        internal static string Normalize(string input)
        {
            string barcode = input?.Trim();
            if (string.IsNullOrEmpty(barcode)) return null;
            if (barcode.Length > MaxLength || barcode.Any(char.IsControl))
                throw new ArgumentException("Enter a barcode of up to 64 characters without line breaks or control characters.");
            return barcode;
        }

        internal static bool MatchesSearch(Product product, string query) =>
            query.Length == 0 ||
            (product.ProductName ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
            (product.ProductCode ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
            (product.Barcode ?? string.Empty).IndexOf(query, StringComparison.Ordinal) >= 0;

        internal static string ProductChoice(Product product)
        {
            string nameAndSku = product.ProductName + " · " + product.ProductCode;
            return string.IsNullOrEmpty(product.Barcode) ? nameAndSku : nameAndSku + " · " + product.Barcode;
        }

        public static IReadOnlyList<Product> FindMatches(IEnumerable<Product> catalog, string input, bool includeInactive = false)
        {
            string code = input?.Trim();
            if (string.IsNullOrEmpty(code))
                return Array.Empty<Product>();

            var candidates = includeInactive ? catalog : catalog.Where(product => product.IsActive);
            var matches = candidates.Where(product =>
                string.Equals(product.Barcode?.Trim(), code, StringComparison.Ordinal)).ToList();
            if (matches.Count > 0)
                return matches;

            return candidates.Where(product =>
                string.Equals(product.ProductCode?.Trim(), code, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
