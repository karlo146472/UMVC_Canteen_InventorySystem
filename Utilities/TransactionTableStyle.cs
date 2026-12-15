using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class TransactionTableStyle
    {
        // The cashier transaction card measures 406 pixels at 96 DPI after font scaling.
        internal const int CardHeight = 406;
        internal const int HeaderHeight = 40;
        internal const int RowHeight = 63;
        internal static readonly Font BoldText = new Font("Segoe UI", 10F, FontStyle.Bold);
        internal static readonly Color SelectedRowColor = Color.FromArgb(255, 242, 201);
        private static readonly Font BodyText = new Font("Segoe UI", 10F);
        private static readonly Color TextColor = Color.FromArgb(108, 99, 90);
        private static readonly Padding CellPadding = new Padding(10, 0, 0, 0);

        internal static void FitScrollableSections(Panel viewport, TableLayoutPanel sections, int minimumGridHeight)
        {
            int fixedHeight = sections.RowStyles.Cast<RowStyle>()
                .Where(row => row.SizeType == SizeType.Absolute).Sum(row => (int)row.Height);
            viewport.AutoScrollMinSize = new Size(viewport.LogicalToDeviceUnits(600),
                fixedHeight + viewport.LogicalToDeviceUnits(minimumGridHeight) + viewport.Padding.Vertical);
        }

        internal static void Apply(DataGridView grid, Panel card, Color selectionColor)
        {
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;
            card.Padding = new Padding(1);

            grid.ColumnHeadersHeight = HeaderHeight;
            grid.RowTemplate.Height = RowHeight;
            grid.GridColor = Color.FromArgb(230, 224, 214);

            var header = grid.ColumnHeadersDefaultCellStyle.Clone();
            header.BackColor = Color.FromArgb(240, 237, 230);
            header.ForeColor = TextColor;
            header.Font = BoldText;
            header.Padding = CellPadding;
            grid.ColumnHeadersDefaultCellStyle = header;

            var body = grid.DefaultCellStyle.Clone();
            body.BackColor = Color.White;
            body.ForeColor = TextColor;
            body.SelectionBackColor = selectionColor;
            body.SelectionForeColor = UiTheme.PrimaryDark;
            body.Font = BodyText;
            body.Padding = CellPadding;
            grid.DefaultCellStyle = body;
            grid.RowTemplate.DefaultCellStyle.SelectionBackColor = selectionColor;
        }
    }
}
