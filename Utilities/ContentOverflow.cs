using System.Drawing;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class ContentOverflow
    {
        internal static void EnableFor(Control root)
        {
            var toolTip = new ToolTip();
            root.Disposed += (sender, e) => toolTip.Dispose();
            AddToolTips(root, toolTip);
        }

        private static void AddToolTips(Control control, ToolTip toolTip)
        {
            if (control is Label || control is Button || control is ComboBox)
            {
                control.MouseEnter += (sender, e) =>
                {
                    string text = control.Text;
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        toolTip.SetToolTip(control, null);
                        return;
                    }

                    Rectangle bounds = control.Parent == null
                        ? control.ClientRectangle
                        : Rectangle.Intersect(control.Bounds, control.Parent.ClientRectangle);
                    int availableWidth = bounds.Width - control.Padding.Horizontal;
                    int availableHeight = bounds.Height - control.Padding.Vertical;
                    if (control is ComboBox)
                        availableWidth -= SystemInformation.VerticalScrollBarWidth;
                    else if (control is Button)
                        availableWidth -= 8;

                    var flags = TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak;
                    var measured = TextRenderer.MeasureText(text, control.Font,
                        new Size(System.Math.Max(1, availableWidth), int.MaxValue), flags);
                    bool clipped = measured.Width > availableWidth || measured.Height > availableHeight;
                    toolTip.SetToolTip(control, clipped ? text : null);
                };
            }

            foreach (Control child in control.Controls)
                AddToolTips(child, toolTip);
        }
    }
}
