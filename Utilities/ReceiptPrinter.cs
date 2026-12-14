using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class ReceiptPrinter
    {
        internal static void PrintReceipt(IWin32Window owner, PosSaleReceipt receipt)
        {
            var header = new[] { "UMVC Canteen", receipt.ReceiptNumber, receipt.PaidAt.ToString("g"), "Cashier: " + receipt.CashierName, "" };
            var items = receipt.Items.Select(item => ProductUnits.FormatQuantity(item.Quantity, item.Product.UnitOfMeasurement) + " × " + item.Product.ProductName + "   " + item.LineTotal.ToString("C2", Peso.Culture));
            var totals = new[] { "", "Subtotal: " + receipt.Subtotal.ToString("C2", Peso.Culture), "Tax: " + receipt.Tax.ToString("C2", Peso.Culture),
                "Total: " + receipt.Total.ToString("C2", Peso.Culture), "Tender: " + receipt.PaymentMethod,
                "Received: " + receipt.AmountTendered.ToString("C2", Peso.Culture), "Change: " + receipt.Change.ToString("C2", Peso.Culture) };
            Print(owner, receipt.ReceiptNumber, header.Concat(items).Concat(totals).ToArray());
        }

        internal static void Print(IWin32Window owner, string title, string[] lines)
        {
            using (var document = new PrintDocument { DocumentName = title })
            using (var font = new Font("Segoe UI", 10))
            using (var dialog = new PrintDialog { Document = document, UseEXDialog = true })
            {
                int current = 0;
                document.PrintPage += (sender, page) =>
                {
                    float y = page.MarginBounds.Top;
                    float height = font.GetHeight(page.Graphics) + 5;
                    while (current < lines.Length && y + height <= page.MarginBounds.Bottom)
                    {
                        page.Graphics.DrawString(lines[current++], font, Brushes.Black, page.MarginBounds.Left, y);
                        y += height;
                    }
                    page.HasMorePages = current < lines.Length;
                };
                if (dialog.ShowDialog(owner) == DialogResult.OK) document.Print();
            }
        }

        internal static void ExportGrid(IWin32Window owner, string name, DataGridView grid)
        {
            using (var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = name + ".csv" })
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return;
                var headers = string.Join(",", grid.Columns.Cast<DataGridViewColumn>().Select(c => Csv(c.HeaderText)));
                var rows = grid.Rows.Cast<DataGridViewRow>().Where(row => !row.IsNewRow)
                    .Select(row => string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(cell => Csv(cell.Value))));
                File.WriteAllLines(dialog.FileName, new[] { headers }.Concat(rows), new UTF8Encoding(true));
            }
        }

        private static string Csv(object value)
        {
            string text = Convert.ToString(value);
            string trimmed = text.TrimStart();
            if (trimmed.Length > 0 && "=+@-".Contains(trimmed[0]) && !decimal.TryParse(trimmed, out _))
                text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }
}
