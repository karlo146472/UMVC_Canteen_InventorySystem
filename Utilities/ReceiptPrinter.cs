using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class ReceiptPrinter
    {
        internal static async Task PrintReceiptAsync(Button button, PosSaleReceipt receipt)
        {
            using (var document = new SalesReceiptDocument(receipt))
                await PrintReview.PrintAsync(button, document, () => document.FitPaperToReceipt()
                    ? null : "This printer uses fixed paper sizes. Longer receipts continue on another page.");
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
