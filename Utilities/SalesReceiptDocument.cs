using System;
using System.Drawing;
using System.Drawing.Printing;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal sealed class SalesReceiptDocument : PrintDocument
    {
        private readonly PosSaleReceipt receipt;
        private int nextItem;

        internal SalesReceiptDocument(PosSaleReceipt receipt)
        {
            this.receipt = receipt ?? throw new ArgumentNullException(nameof(receipt));
            DocumentName = receipt.ReceiptNumber;
            OriginAtMargins = true;
            DefaultPageSettings.Margins = new Margins(20, 20, 20, 20);
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            nextItem = 0;
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            float width = Math.Min(390, e.MarginBounds.Width);
            float scale = Math.Max(.72f, Math.Min(1f, width / 350f));
            if (width < 150 || e.MarginBounds.Height < 430 * scale)
                throw new InvalidOperationException("Choose a larger paper size or use smaller print margins.");

            var page = e.Graphics;
            float left = (e.MarginBounds.Width - width) / 2;
            float y = 14 * scale;
            float step = 32 * scale;
            float bottom = e.MarginBounds.Height - 12 * scale;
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
                float totalsHeight = 43 * scale;
                for (int i = 0; i < totalLabels.Length; i++)
                    totalsHeight += MeasureRow(page, i == 2 ? bold : body, totalLabels[i], totalValues[i], width, totalsLabelWidth, step);

                var logo = Properties.Resources.ReceiptBrand;
                float logoHeight = (continuation ? 32 : 48) * scale;
                float logoWidth = logoHeight * logo.Width / logo.Height;
                page.DrawImage(logo, left + (width - logoWidth) / 2, y, logoWidth, logoHeight);
                y += logoHeight + 5 * scale;
                page.DrawString("UMVC Canteen", title, ink, new RectangleF(left, y, width, 30 * scale), center);
                y += 30 * scale;
                string date = receipt.PaidAt.ToString("dd MMM yyyy  ·  h:mm tt", Peso.Culture);
                string heading = "SALES RECEIPT  ·  " + date;
                float timestampHeight = Math.Max(20 * scale,
                    page.MeasureString(heading, timestamp, (int)width).Height);
                page.DrawString(heading, timestamp, accent, new RectangleF(left, y, width, timestampHeight), center);
                y += timestampHeight + (continuation ? 10 : 26) * scale;

                DrawRule(page, rule, left, width, ref y, 9 * scale);
                float metadataWidth = width * .31f;
                DrawRow(page, body, ink, "Receipt", receipt.ReceiptNumber, left, width, metadataWidth, step, near, near, ref y);
                if (!continuation)
                {
                    DrawRow(page, body, ink, "Register", "01", left, width, metadataWidth, step, near, far, ref y);
                    DrawRow(page, body, ink, "Cashier", receipt.CashierName, left, width, metadataWidth, step, near, near, ref y);
                }
                DrawRule(page, rule, left, width, ref y, 7 * scale);

                int firstItem = nextItem;
                float itemsTop = y;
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
                    DrawRow(page, body, ink, label, amount, left, width, labelWidth, step, near, far, ref y);
                    nextItem++;
                }

                if (nextItem < receipt.Items.Count || y + totalsHeight > bottom)
                {
                    if (nextItem == firstItem)
                        throw new InvalidOperationException("The receipt does not fit on this paper size.");
                    e.HasMorePages = true;
                    return;
                }

                y = Math.Max(y, Math.Min(itemsTop + 113 * scale, bottom - totalsHeight));
                DrawRule(page, rule, left, width, ref y, 8 * scale);
                for (int i = 0; i < totalLabels.Length; i++)
                    DrawRow(page, i == 2 ? bold : body, ink, totalLabels[i], totalValues[i], left, width, totalsLabelWidth, step, near, far, ref y);
                DrawRule(page, rule, left, width, ref y, 9 * scale);
                page.DrawString("Thank you for your purchase!", body, ink, new RectangleF(left, y, width, 26 * scale), center);
            }
        }

        private static string Money(decimal amount) => amount.ToString("C2", Peso.Culture);

        private static void DrawRule(Graphics page, Pen rule, float x, float width, ref float y, float gap)
        {
            page.DrawLine(rule, x, y, x + width, y);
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
            float x, float width, float labelWidth, float minimum, StringFormat left, StringFormat right, ref float y)
        {
            float height = MeasureRow(page, font, label, value, width, labelWidth, minimum);
            page.DrawString(label, font, ink, new RectangleF(x, y, labelWidth, height), left);
            page.DrawString(value, font, ink, new RectangleF(x + labelWidth, y, width - labelWidth, height), right);
            y += height;
        }
    }
}
