using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal sealed class SalesReportDocument : PrintDocument
    {
        internal sealed class Line
        {
            internal Line(string product, string units, string sales)
            {
                Product = product;
                Units = units;
                Sales = sales;
            }

            internal string Product { get; }
            internal string Units { get; }
            internal string Sales { get; }
        }

        private readonly string periodLabel;
        private readonly string gross;
        private readonly string refunds;
        private readonly string net;
        private readonly IReadOnlyList<Line> lines;
        private int nextLine;
        private int pageNumber;

        internal SalesReportDocument(DateTime start, DateTime end, string period, string gross,
            string refunds, string net, IReadOnlyList<Line> lines)
        {
            this.gross = gross;
            this.refunds = refunds;
            this.net = net;
            this.lines = lines;
            var lastDay = end.AddDays(-1);
            string dates = start.ToString("dd MMM yyyy", Peso.Culture);
            if (lastDay != start) dates += " - " + lastDay.ToString("dd MMM yyyy", Peso.Culture);
            periodLabel = period + "  |  " + dates;
            DocumentName = "UMVC Canteen - Sales report - " + start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            OriginAtMargins = true;
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            nextLine = 0;
            pageNumber = 0;
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            var bounds = new RectangleF(0, 0, e.MarginBounds.Width, e.MarginBounds.Height);
            nextLine = DrawPage(e.Graphics, bounds, nextLine, ++pageNumber);
            e.HasMorePages = nextLine < lines.Count;
        }

        internal int DrawPage(Graphics graphics, RectangleF bounds, int firstLine, int page)
        {
            if (bounds.Width < 320 || bounds.Height < 350)
                throw new InvalidOperationException("Choose a larger paper size or reduce the print margins.");

            using (var title = new Font("Segoe UI", 23, FontStyle.Bold))
            using (var section = new Font("Segoe UI", 13, FontStyle.Bold))
            using (var total = new Font("Segoe UI", 15, FontStyle.Bold))
            using (var body = new Font("Segoe UI", 10))
            using (var small = new Font("Segoe UI", 9))
            using (var emphatic = new Font("Segoe UI", 9, FontStyle.Bold))
            using (var ink = new SolidBrush(UiTheme.PrimaryDark))
            using (var muted = new SolidBrush(UiTheme.MutedBrown))
            using (var accent = new SolidBrush(UiTheme.PrimaryYellow))
            using (var pale = new SolidBrush(UiTheme.MainBackground))
            using (var rule = new Pen(UiTheme.InputBorder))
            using (var left = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.Word })
            using (var right = new StringFormat(left) { Alignment = StringAlignment.Far })
            {
                float y = bounds.Top;
                graphics.FillRectangle(accent, bounds.Left, y, 34, 4);
                graphics.DrawString("UMVC CANTEEN", emphatic, muted, new PointF(bounds.Left, y + 12));
                graphics.DrawString("Sales report", title, ink, new PointF(bounds.Left, y + 29));
                graphics.DrawString(periodLabel, body, muted, new PointF(bounds.Left, y + 68));
                y += 97;

                if (page == 1)
                {
                    const float gap = 12;
                    float width = (bounds.Width - gap * 2) / 3;
                    var labels = new[] { "Gross sales", "Refunds", "Net sales" };
                    var values = new[] { gross, refunds, net };
                    for (int i = 0; i < labels.Length; i++)
                    {
                        float x = bounds.Left + i * (width + gap);
                        graphics.FillRectangle(i == 2 ? accent : pale, x, y, width, 63);
                        graphics.DrawString(labels[i], emphatic, ink, new RectangleF(x + 10, y + 7, width - 20, 18), left);
                        graphics.DrawString(values[i], total, ink, new RectangleF(x + 10, y + 27, width - 20, 26), left);
                    }
                    y += 84;
                }

                graphics.DrawString(page == 1 ? "Product sales" : "Product sales (continued)", section, ink,
                    new PointF(bounds.Left, y));
                y += 28;

                const float padding = 10;
                const float headerHeight = 28;
                float productWidth = bounds.Width * 0.60f;
                float unitsWidth = bounds.Width * 0.16f;
                float salesWidth = bounds.Width - productWidth - unitsWidth;
                float unitsX = bounds.Left + productWidth;
                float salesX = unitsX + unitsWidth;
                graphics.FillRectangle(ink, bounds.Left, y, bounds.Width, headerHeight);
                graphics.DrawString("Product", emphatic, Brushes.White,
                    new RectangleF(bounds.Left + padding, y, productWidth - 2 * padding, headerHeight), left);
                graphics.DrawString("Net units", emphatic, Brushes.White,
                    new RectangleF(unitsX, y, unitsWidth - padding, headerHeight), right);
                graphics.DrawString("Net sales", emphatic, Brushes.White,
                    new RectangleF(salesX, y, salesWidth - padding, headerHeight), right);
                y += headerHeight;

                float footer = bounds.Bottom - 24;
                int index = firstLine;
                for (; index < lines.Count; index++)
                {
                    Line line = lines[index];
                    float nameHeight = graphics.MeasureString(line.Product, body, (int)(productWidth - 2 * padding), left).Height;
                    float height = Math.Max(26, (float)Math.Ceiling(nameHeight) + 10);
                    if (y + height > footer - 10) break;
                    if (index % 2 == 0) graphics.FillRectangle(pale, bounds.Left, y, bounds.Width, height);
                    graphics.DrawString(line.Product, body, ink,
                        new RectangleF(bounds.Left + padding, y, productWidth - 2 * padding, height), left);
                    graphics.DrawString(line.Units, body, ink, new RectangleF(unitsX, y, unitsWidth - padding, height), right);
                    graphics.DrawString(line.Sales, body, ink, new RectangleF(salesX, y, salesWidth - padding, height), right);
                    y += height;
                    graphics.DrawLine(rule, bounds.Left, y, bounds.Right, y);
                }

                if (lines.Count == 0)
                    graphics.DrawString("No product sales for this period.", body, muted, new PointF(bounds.Left + padding, y + 9));
                else if (index == firstLine && page > 1)
                    throw new InvalidOperationException("The report rows do not fit on this paper size.");

                graphics.DrawLine(rule, bounds.Left, footer, bounds.Right, footer);
                graphics.DrawString("UMVC Canteen  |  Sales report", small, muted,
                    new RectangleF(bounds.Left, footer + 3, bounds.Width * 0.7f, 18), left);
                graphics.DrawString("Page " + page.ToString(CultureInfo.InvariantCulture), small, muted,
                    new RectangleF(bounds.Left, footer + 3, bounds.Width, 18), right);
                return index;
            }
        }
    }
}
