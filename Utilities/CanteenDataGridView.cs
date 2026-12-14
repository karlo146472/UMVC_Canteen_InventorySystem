using System.Drawing;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    public sealed class CanteenDataGridView : DataGridView
    {
        public CanteenDataGridView()
        {
            EnableHeadersVisualStyles = false;
            ShowCellToolTips = true;
            ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
        }

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            base.OnCellPainting(e);

            if (e.Handled || (e.RowIndex >= 0 && e.ColumnIndex >= 0)) return;

            if ((e.PaintParts & DataGridViewPaintParts.Background) != 0)
            {
                using (var brush = new SolidBrush(e.CellStyle.BackColor))
                    e.Graphics.FillRectangle(brush, Rectangle.Intersect(e.CellBounds, e.ClipBounds));
            }

            e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground));
            e.Handled = true;
        }
    }
}
