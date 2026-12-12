using System;
using System.Drawing;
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
