using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    internal static class ClerkGridBadges
    {
        internal static void Format(DataGridViewCellFormattingEventArgs e)
        {
            switch (e.Value as string)
            {
                case "Stock in":
                case "In stock":
                    e.CellStyle.BackColor = Color.FromArgb(231, 241, 234);
                    e.CellStyle.ForeColor = Color.FromArgb(40, 98, 73);
                    break;
                case "Adjustment":
                case "Low stock":
                    e.CellStyle.BackColor = Color.FromArgb(255, 242, 207);
                    e.CellStyle.ForeColor = Color.FromArgb(156, 69, 28);
                    break;
                case "Stock out":
                case "Out of stock":
                    e.CellStyle.BackColor = Color.FromArgb(253, 232, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(180, 35, 24);
                    break;
            }
        }

        // Paint only the status badge. The grid still draws the row dividers and focus cue.
        internal static void Paint(DataGridView grid, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                !(e.FormattedValue is string status) || string.IsNullOrEmpty(status))
                return;

            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            Color background = selected ? e.CellStyle.SelectionBackColor : grid.DefaultCellStyle.BackColor;
            using (var brush = new SolidBrush(background))
                e.Graphics.FillRectangle(brush, e.CellBounds);

            int padding = e.CellStyle.Padding.Left;
            int height = Math.Min(e.CellBounds.Height - 4, (int)Math.Round(23 * grid.DeviceDpi / 96f));
            int width = Math.Min(e.CellBounds.Width - padding - 3,
                TextRenderer.MeasureText(status, e.CellStyle.Font).Width + padding);
            if (width > 0 && height > 0)
            {
                var bounds = new Rectangle(e.CellBounds.Left + padding,
                    e.CellBounds.Top + (e.CellBounds.Height - height) / 2, width, height);
                DrawStatusBadge(e.Graphics, bounds, e.CellStyle.BackColor);
                TextRenderer.DrawText(e.Graphics, status, e.CellStyle.Font, bounds, e.CellStyle.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border | DataGridViewPaintParts.Focus);
            e.Handled = true;
        }

        private static void DrawStatusBadge(Graphics graphics, Rectangle bounds, Color fillColor)
        {
            int diameter = Math.Min(bounds.Width, bounds.Height) / 2;
            if (diameter == 0)
                return;

            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(fillColor))
            {
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();

                GraphicsState state = graphics.Save();
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillPath(brush, path);
                graphics.Restore(state);
            }
        }
    }
}
