using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class ProductUnits
    {
        private static readonly KeyValuePair<string, string>[] Choices =
        {
            new KeyValuePair<string, string>("", "Select Unit"),
            new KeyValuePair<string, string>("pc", "Piece (pc)"),
            new KeyValuePair<string, string>("pack", "Pack"),
            new KeyValuePair<string, string>("bottle", "Bottle"),
            new KeyValuePair<string, string>("can", "Can"),
            new KeyValuePair<string, string>("box", "Box"),
            new KeyValuePair<string, string>("kg", "Kilogram (kg)"),
            new KeyValuePair<string, string>("g", "Gram (g)"),
            new KeyValuePair<string, string>("L", "Liter (L)"),
            new KeyValuePair<string, string>("mL", "Milliliter (mL)"),
            new KeyValuePair<string, string>("set", "Set")
        };

        internal static bool IsValid(string unit) =>
            !string.IsNullOrEmpty(unit) && System.Array.Exists(Choices, choice => choice.Key == unit);

        internal static void Populate(ComboBox picker)
        {
            picker.DisplayMember = "Value";
            foreach (var choice in Choices) picker.Items.Add(choice);
            picker.SelectedIndex = 0;
        }

        internal static void Select(ComboBox picker, string unit)
        {
            picker.SelectedIndex = System.Math.Max(0, System.Array.FindIndex(Choices, choice => choice.Key == unit));
        }

        internal static string Selected(ComboBox picker) =>
            picker.SelectedItem is KeyValuePair<string, string> choice ? choice.Key : null;

        internal static string FormatStockQuantity(long quantity, string unit) =>
            IsValid(unit) ? FormatQuantity(quantity, unit) : $"{quantity:N0} {(quantity == 1 || quantity == -1 ? "unit" : "units")}";

        internal static string FormatQuantity(long quantity, string unit)
        {
            string count = quantity.ToString("N0", CultureInfo.CurrentCulture);
            if (!IsValid(unit)) return count;
            if (quantity != 1 && quantity != -1)
            {
                switch (unit)
                {
                    case "pc": unit = "pcs"; break;
                    case "box": unit = "boxes"; break;
                    case "pack":
                    case "bottle":
                    case "can":
                    case "set": unit += "s"; break;
                }
            }
            return count + " " + unit;
        }
    }
}
