using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class ButtonLoading
    {
        private const TextFormatFlags SingleLine = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        private static readonly Size UnboundedText = new Size(short.MaxValue, short.MaxValue);

        internal static Task RunAsync(Button button, string status, Action work) =>
            RunAsync(button, status, () => { work(); return true; });

        internal static async Task<T> RunAsync<T>(Button button, string status, Func<T> work)
        {
            var form = button.FindForm();
            bool formEnabled = form?.Enabled == true;
            bool buttonEnabled = button.Enabled;
            bool autoSize = button.AutoSize;
            Size originalSize = button.Size;
            string originalText = button.Text;
            string originalName = button.AccessibleName;
            int angle = 0;

            // Prevent navigation, repeat submissions, and edits while the request is in flight.
            FormClosingEventHandler preventClose = (sender, args) => args.Cancel = true;
            if (form != null)
            {
                form.FormClosing += preventClose;
                form.Enabled = false;
            }
            button.Enabled = false;

            PaintEventHandler paint = (sender, args) => PaintStatus(button, args.Graphics, status, angle);
            using (var timer = new Timer { Interval = 180 })
            {
                timer.Tick += (sender, args) =>
                {
                    if (button.IsDisposed) return;
                    if (timer.Interval == 180)
                    {
                        if (autoSize)
                        {
                            button.AutoSize = false;
                            button.Size = originalSize;
                            if (button.Parent is FlowLayoutPanel)
                            {
                                int textWidth = TextRenderer.MeasureText(status, button.Font, UnboundedText, SingleLine).Width;
                                button.Width = Math.Max(button.Width, textWidth + button.LogicalToDeviceUnits(37));
                            }
                        }
                        button.Text = string.Empty;
                        button.AccessibleName = status;
                        button.Paint += paint;
                        timer.Interval = 45;
                    }
                    angle = (angle + 24) % 360;
                    button.Invalidate();
                };
                try
                {
                    timer.Start();
                    return await Task.Run(work);
                }
                finally
                {
                    timer.Stop();
                    if (form != null && !form.IsDisposed)
                    {
                        form.FormClosing -= preventClose;
                        form.Enabled = formEnabled;
                    }
                    if (!button.IsDisposed)
                    {
                        button.Paint -= paint;
                        button.Text = originalText;
                        if (autoSize && !button.AutoSize)
                            button.Size = originalSize;
                        button.AutoSize = autoSize;
                        button.AccessibleName = originalName;
                        button.Enabled = buttonEnabled;
                        button.Invalidate();
                    }
                }
            }
        }

        private static void PaintStatus(Button button, Graphics graphics, string text, int angle)
        {
            float scale = button.DeviceDpi / 96f;
            int ring = (int)Math.Round(13 * scale);
            int gap = (int)Math.Round(8 * scale);
            int inset = button.LogicalToDeviceUnits(4);
            int availableWidth = Math.Max(1, button.ClientSize.Width - ring - gap - 2 * inset);
            Size textSize = TextRenderer.MeasureText(graphics, text, button.Font, UnboundedText, SingleLine);
            var textFlags = SingleLine;
            if (textSize.Width > availableWidth)
            {
                textFlags = TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak;
                textSize = TextRenderer.MeasureText(graphics, text, button.Font,
                    new Size(availableWidth, short.MaxValue), textFlags);
            }
            int left = Math.Max(inset, (button.ClientSize.Width - ring - gap - textSize.Width) / 2);
            int top = (button.ClientSize.Height - ring) / 2;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var track = new Pen(Color.FromArgb(75, button.ForeColor), 2 * scale))
            using (var arc = new Pen(button.ForeColor, 2 * scale) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                graphics.DrawEllipse(track, left, top, ring, ring);
                graphics.DrawArc(arc, left, top, ring, ring, angle, 105);
            }
            var textBounds = new Rectangle(left + ring + gap, Math.Max(0, (button.ClientSize.Height - textSize.Height) / 2),
                textSize.Width, textSize.Height);
            TextRenderer.DrawText(graphics, text, button.Font, textBounds, button.ForeColor, textFlags);
        }
    }
}
