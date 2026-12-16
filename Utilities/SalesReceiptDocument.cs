using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.InteropServices;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal sealed class SalesReceiptDocument : PrintDocument
    {
        private const int ReceiptRollWidth = 315; // Approximately 80 mm, in hundredths of an inch.
        private const int PaperLengthTolerance = 2;
        private const int LogPixelsX = 88;
        private const int LogPixelsY = 90;
        private const int PhysicalWidth = 110;
        private const int PhysicalHeight = 111;
        private readonly PosSaleReceipt receipt;
        private int nextItem;

        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr deviceContext, int capability);

        internal SalesReceiptDocument(PosSaleReceipt receipt)
        {
            this.receipt = receipt ?? throw new ArgumentNullException(nameof(receipt));
            DocumentName = receipt.ReceiptNumber;
            OriginAtMargins = true;
            DefaultPageSettings.Margins = new Margins(10, 10, 10, 10);
        }

        internal bool FitPaperToReceipt()
        {
            var settings = DefaultPageSettings;
            settings.Landscape = false;
            var selected = settings.PaperSize;
            var sizes = PrinterSettings.PaperSizes.Cast<PaperSize>().ToArray();
            var supported = sizes
                .Where(paper => paper.Width >= 215 && paper.Width <= 720 && paper.Height >= 350 &&
                    paper.Height >= receipt.Items.Count * 23f &&
                    (paper.Width <= 330 || paper.Height <= 1200) &&
                    paper.PaperName.IndexOf("Envelope", StringComparison.OrdinalIgnoreCase) < 0 &&
                    paper.Kind.ToString().IndexOf("Envelope", StringComparison.OrdinalIgnoreCase) < 0);
            if (selected.Width >= 215 && selected.Width <= 330)
                supported = supported.Where(paper => Math.Abs(paper.Width - selected.Width) <= 8);

            using (var measurement = PrinterSettings.CreateMeasurementGraphics(settings))
            {
                // Keep the selected roll width, or use the available width closest to 80 mm.
                int rollWidth = selected.Width >= 215 && selected.Width <= 330 ? selected.Width : sizes
                    .Where(paper => paper.Width >= 215 && paper.Width <= 330 && paper.Height >= 400 &&
                        paper.PaperName.IndexOf("Envelope", StringComparison.OrdinalIgnoreCase) < 0)
                    .OrderBy(paper => Math.Abs(paper.Width - ReceiptRollWidth))
                    .Select(paper => paper.Width)
                    .DefaultIfEmpty(ReceiptRollWidth)
                    .First();
                if (TrySetContinuousPaper(settings, measurement, rollWidth))
                    return true;

                foreach (var paper in supported.OrderBy(size => (long)size.Width * size.Height))
                {
                    SetPaper(settings, paper);
                    var bounds = settings.Bounds;
                    var margins = settings.Margins;
                    int contentWidth = bounds.Width - margins.Left - margins.Right;
                    if (contentWidth < 150)
                        continue;
                    if (MeasurePaperLength(measurement, paper.Width, margins) <= bounds.Height)
                        return false;
                }
            }

            // A long receipt can still use multiple pages on the printer's selected paper.
            SetPaper(settings, selected);
            return false;
        }

        private bool TrySetContinuousPaper(PageSettings settings, Graphics measurement, int width)
        {
            var originalPaper = settings.PaperSize;
            int length = MeasurePaperLength(measurement, width, new Margins(10, 10, 10, 10));
            try
            {
                // Recheck the measured length after applying the printer's hard margins.
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    if (length * 2.54 > short.MaxValue)
                        break;

                    var paper = new PaperSize("Continuous receipt", width, length);
                    settings.PaperSize = paper;
                    if (!DriverAcceptedPaper(settings, paper))
                        break;

                    SetPaper(settings, paper);
                    if (width - settings.Margins.Left - settings.Margins.Right < 150)
                        break;
                    int required = MeasurePaperLength(measurement, width, settings.Margins);
                    if (required <= length && length - required <= PaperLengthTolerance)
                        return true;
                    length = required;
                }
            }
            catch (Exception exception) when (exception is ExternalException || exception is ArgumentException)
            {
                // A fixed-size driver may reject the custom form instead of substituting its default.
            }

            SetPaper(settings, originalPaper);
            return false;
        }

        private int MeasurePaperLength(Graphics measurement, int width, Margins margins)
        {
            int item = 0;
            float height = LayoutReceipt(measurement, width - margins.Left - margins.Right,
                float.MaxValue, false, ref item, out _);
            return (int)Math.Ceiling(height) + margins.Top + margins.Bottom + 2;
        }

        private bool DriverAcceptedPaper(PageSettings settings, PaperSize paper)
        {
            using (var graphics = PrinterSettings.CreateMeasurementGraphics(settings))
            {
                var handle = graphics.GetHdc();
                try
                {
                    int dpiX = GetDeviceCaps(handle, LogPixelsX);
                    int dpiY = GetDeviceCaps(handle, LogPixelsY);
                    return dpiX > 0 && dpiY > 0 &&
                        Math.Abs(GetDeviceCaps(handle, PhysicalWidth) * 100.0 / dpiX - paper.Width) <= PaperLengthTolerance &&
                        Math.Abs(GetDeviceCaps(handle, PhysicalHeight) * 100.0 / dpiY - paper.Height) <= PaperLengthTolerance;
                }
                finally
                {
                    graphics.ReleaseHdc(handle);
                }
            }
        }

        private static void SetPaper(PageSettings settings, PaperSize paper)
        {
            settings.PaperSize = paper;
            var printable = settings.PrintableArea;
            var bounds = settings.Bounds;
            settings.Margins = new Margins(
                Math.Max(10, (int)Math.Ceiling(printable.Left)),
                Math.Max(10, (int)Math.Ceiling(bounds.Width - printable.Right)),
                Math.Max(10, (int)Math.Ceiling(printable.Top)),
                Math.Max(10, (int)Math.Ceiling(bounds.Height - printable.Bottom)));
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            nextItem = 0;
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            LayoutReceipt(e.Graphics, e.MarginBounds.Width, e.MarginBounds.Height, true, ref nextItem, out bool hasMorePages);
            e.HasMorePages = hasMorePages;
        }

        private float LayoutReceipt(Graphics page, float printableWidth, float printableHeight, bool draw,
            ref int nextItem, out bool hasMorePages)
        {
            hasMorePages = false;
            float width = Math.Min(390, printableWidth);
            float scale = Math.Max(.72f, Math.Min(1f, width / 350f));
            if (width < 150 || printableHeight < 430 * scale)
                throw new InvalidOperationException("Choose a larger paper size or use smaller print margins.");

            float left = (printableWidth - width) / 2;
            float y = 14 * scale;
            float step = 32 * scale;
            float bottom = printableHeight - 12 * scale;
            bool continuation = nextItem > 0;

            using (var title = new Font("Segoe UI", 18 * scale, FontStyle.Bold))
            using (var timestamp = new Font("Segoe UI", 9 * scale, FontStyle.Bold))
            using (var body = new Font("Consolas", 9 * scale))
            using (var bold = new Font("Consolas", 9 * scale, FontStyle.Bold))
            using (var accent = new SolidBrush(UiTheme.AccentBrown))
            using (var ink = new SolidBrush(UiTheme.PrimaryDark))
            using (var rule = new Pen(UiTheme.InputBorder))
            using (var near = new StringFormat { LineAlignment = StringAlignment.Center })
            using (var far = new StringFormat(near) { Alignment = StringAlignment.Far })
            using (var center = new StringFormat(near) { Alignment = StringAlignment.Center })
            {
                string tender = receipt.PaymentMethod == "Cash" ? "Cash received" : "Card payment";
                var totalLabels = new[] { "Subtotal", "Sales tax", "TOTAL", tender, "Change" };
                var totalValues = new[] { Money(receipt.Subtotal), Money(receipt.Tax), Money(receipt.Total), Money(receipt.AmountTendered), Money(receipt.Change) };
                float totalsLabelWidth = width * .56f;
                float totalsHeight = 49 * scale;
                for (int i = 0; i < totalLabels.Length; i++)
                    totalsHeight += MeasureRow(page, i == 2 ? bold : body, totalLabels[i], totalValues[i], width, totalsLabelWidth, step);

                var logo = Properties.Resources.ReceiptBrand;
                float logoHeight = (continuation ? 32 : 48) * scale;
                float logoWidth = logoHeight * logo.Width / logo.Height;
                if (draw) page.DrawImage(logo, left + (width - logoWidth) / 2, y, logoWidth, logoHeight);
                y += logoHeight + 5 * scale;
                if (draw) page.DrawString("UMVC Canteen", title, ink, new RectangleF(left, y, width, 30 * scale), center);
                y += 30 * scale;
                string date = receipt.PaidAt.ToString("dd MMM yyyy  ·  h:mm tt", Peso.Culture);
                string heading = "SALES RECEIPT  ·  " + date;
                float timestampHeight = Math.Max(20 * scale,
                    page.MeasureString(heading, timestamp, (int)width).Height);
                if (draw) page.DrawString(heading, timestamp, accent, new RectangleF(left, y, width, timestampHeight), center);
                y += timestampHeight + (continuation ? 10 : 26) * scale;

                DrawRule(page, rule, left, width, ref y, 9 * scale, draw);
                float metadataWidth = width * .31f;
                DrawRow(page, body, ink, "Receipt", receipt.ReceiptNumber, left, width, metadataWidth, step, near, near, ref y, draw);
                if (!continuation)
                {
                    DrawRow(page, body, ink, "Register", "01", left, width, metadataWidth, step, near, far, ref y, draw);
                    DrawRow(page, body, ink, "Cashier", receipt.CashierName, left, width, metadataWidth, step, near, near, ref y, draw);
                }
                DrawRule(page, rule, left, width, ref y, 7 * scale, draw);

                int firstItem = nextItem;
                while (nextItem < receipt.Items.Count)
                {
                    var item = receipt.Items[nextItem];
                    string label = ProductUnits.FormatQuantity(item.Quantity, item.Product.UnitOfMeasurement) + " × " + item.Product.ProductName;
                    string amount = Money(item.LineTotal);
                    float labelWidth = width - page.MeasureString(amount, body).Width - 12 * scale;
                    float height = MeasureRow(page, body, label, amount, width, labelWidth, step);
                    if (y + height > bottom) break;
                    // Carry the final item over with the totals when the current page is nearly full.
                    if (nextItem > firstItem && nextItem == receipt.Items.Count - 1 && y + height + totalsHeight > bottom) break;
                    DrawRow(page, body, ink, label, amount, left, width, labelWidth, step, near, far, ref y, draw);
                    nextItem++;
                }

                if (nextItem < receipt.Items.Count || y + totalsHeight > bottom)
                {
                    if (nextItem == firstItem)
                        throw new InvalidOperationException("The receipt does not fit on this paper size.");
                    hasMorePages = true;
                    return y;
                }

                y += 6 * scale;
                DrawRule(page, rule, left, width, ref y, 8 * scale, draw);
                for (int i = 0; i < totalLabels.Length; i++)
                    DrawRow(page, i == 2 ? bold : body, ink, totalLabels[i], totalValues[i], left, width, totalsLabelWidth, step, near, far, ref y, draw);
                DrawRule(page, rule, left, width, ref y, 9 * scale, draw);
                if (draw)
                    page.DrawString("Thank you for your purchase!", body, ink, new RectangleF(left, y, width, 26 * scale), center);
                return y + 38 * scale;
            }
        }

        private static string Money(decimal amount) => amount.ToString("C2", Peso.Culture);

        private static void DrawRule(Graphics page, Pen rule, float x, float width, ref float y, float gap, bool draw)
        {
            if (draw) page.DrawLine(rule, x, y, x + width, y);
            y += gap;
        }

        private static float MeasureRow(Graphics page, Font font, string label, string value,
            float width, float labelWidth, float minimum)
        {
            float labelHeight = page.MeasureString(label, font, (int)labelWidth).Height;
            float valueHeight = page.MeasureString(value, font, (int)(width - labelWidth)).Height;
            return Math.Max(minimum, (float)Math.Ceiling(Math.Max(labelHeight, valueHeight)) + 6);
        }

        private static void DrawRow(Graphics page, Font font, Brush ink, string label, string value,
            float x, float width, float labelWidth, float minimum, StringFormat left, StringFormat right, ref float y, bool draw)
        {
            float height = MeasureRow(page, font, label, value, width, labelWidth, minimum);
            if (draw)
            {
                page.DrawString(label, font, ink, new RectangleF(x, y, labelWidth, height), left);
                page.DrawString(value, font, ink, new RectangleF(x + labelWidth, y, width - labelWidth, height), right);
            }
            y += height;
        }
    }
}
