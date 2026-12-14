using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class ProductCatalogStyle
    {
        internal const int RowHeight = 76;
        internal static readonly Color ProductColor = Color.FromArgb(41, 37, 34);
        internal static readonly Color DetailColor = Color.FromArgb(109, 100, 91);
        internal static readonly Color DividerColor = Color.FromArgb(230, 224, 214);
        internal static readonly Font ProductFont = new Font("Segoe UI", 9.5F);
        internal static readonly Font DetailFont = new Font("Segoe UI", 9F);
        internal static readonly Font PriceFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        private static readonly Color SelectedRowColor = Color.FromArgb(246, 224, 160);

        internal static string ProductTitle(string name, string category) =>
            string.IsNullOrWhiteSpace(category) ? name : name + Environment.NewLine + category;

        internal static void EnableBarcodeCopy(Label cell, Func<string> getBarcode)
        {
            var menu = new ContextMenuStrip();
            var copy = menu.Items.Add("Copy barcode");
            menu.Opening += (sender, e) => e.Cancel = string.IsNullOrEmpty(getBarcode());
            copy.Click += (sender, e) =>
            {
                string barcode = getBarcode();
                if (string.IsNullOrEmpty(barcode)) return;

                try
                {
                    Clipboard.SetDataObject(barcode, true, 5, 50);
                }
                catch (System.Runtime.InteropServices.ExternalException)
                {
                    MessageBox.Show(cell, "The clipboard is busy. Try copying the barcode again.",
                        "Copy barcode", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            cell.ContextMenuStrip = menu;
            cell.Disposed += (sender, e) => menu.Dispose();
        }

        internal static int WrapBarcode(Label label, string barcode)
        {
            string text = string.IsNullOrEmpty(barcode) ? "—" : barcode;
            int availableWidth = Math.Max(1, label.Width - label.Padding.Horizontal);
            const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            var wrapped = new StringBuilder();
            string line = string.Empty;
            int lines = 1;
            var characters = StringInfo.GetTextElementEnumerator(text);
            while (characters.MoveNext())
            {
                string character = characters.GetTextElement();
                if (line.Length > 0 && TextRenderer.MeasureText(line + character, label.Font, Size.Empty, flags).Width > availableWidth)
                {
                    wrapped.AppendLine(line);
                    line = string.Empty;
                    lines++;
                }
                line += character;
            }
            wrapped.Append(line);
            string display = wrapped.ToString();
            if (label.Text != display) label.Text = display;
            label.AccessibleName = "Barcode " + text;
            return lines * TextRenderer.MeasureText("0", label.Font, Size.Empty, flags).Height;
        }

        internal static void Apply(DataGridView grid, Panel card, DataGridViewColumn product, DataGridViewColumn category,
            DataGridViewColumn price, DataGridViewColumn stock)
        {
            TransactionTableStyle.Apply(grid, card, SelectedRowColor);
            product.DefaultCellStyle.Font = TransactionTableStyle.BoldText;
            product.DefaultCellStyle.ForeColor = ProductColor;
            product.FillWeight += category.FillWeight;
            product.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            category.Visible = false;
            price.HeaderText = "Price";
            stock.HeaderText = "Stock";
            stock.DisplayIndex = price.DisplayIndex + 1;

            grid.CellFormatting += (sender, e) =>
            {
                if (e.ColumnIndex != product.Index || e.RowIndex < 0) return;

                string categoryName = grid.Rows[e.RowIndex].Cells[category.Index].Value as string;
                e.Value = ProductTitle(e.Value as string, categoryName);
                e.FormattingApplied = true;
            };

            grid.CellPainting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != product.Index ||
                    (e.State & DataGridViewElementStates.Selected) == 0) return;

                e.Paint(e.ClipBounds, e.PaintParts);
                var edge = new Rectangle(e.CellBounds.Left, e.CellBounds.Top, grid.LogicalToDeviceUnits(3), e.CellBounds.Height - 1);
                using (var brush = new SolidBrush(UiTheme.AccentBrown))
                    e.Graphics.FillRectangle(brush, Rectangle.Intersect(edge, e.ClipBounds));
                e.Handled = true;
            };
        }
    }
}
