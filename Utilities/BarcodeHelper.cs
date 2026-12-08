using System;
using System.Collections.Generic;
using System.Linq;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class BarcodeHelper
    {
        public static IReadOnlyList<Product> FindMatches(IEnumerable<Product> catalog, string input)
        {
            string code = input?.Trim();
            if (string.IsNullOrEmpty(code))
                return Array.Empty<Product>();

            var matches = catalog.Where(product => product.IsActive &&
                string.Equals(product.Barcode?.Trim(), code, StringComparison.Ordinal)).ToList();
            if (matches.Count > 0)
                return matches;

            return catalog.Where(product => product.IsActive &&
                string.Equals(product.ProductCode?.Trim(), code, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
