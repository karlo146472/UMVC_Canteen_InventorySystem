using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class ButtonLoading
    {
        internal static Task RunAsync(Button button, string status, Action work) =>
            RunAsync(button, status, () => { work(); return true; });

        internal static async Task<T> RunAsync<T>(Button button, string status, Func<T> work)
        {
            var form = button.FindForm();
            bool formEnabled = form?.Enabled == true;
            bool buttonEnabled = button.Enabled;
            bool autoSize = button.AutoSize;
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
                            Size size = button.Size;
                            button.AutoSize = false;
                            button.Size = size;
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
            int inset = (int)Math.Round(8 * scale);
            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
            int textWidth = Math.Max(0, Math.Min(TextRenderer.MeasureText(graphics, text, button.Font,
                Size.Empty, flags).Width, button.ClientSize.Width - ring - gap - 2 * inset));
            int left = (button.ClientSize.Width - ring - gap - textWidth) / 2;
            int top = (button.ClientSize.Height - ring) / 2;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var track = new Pen(Color.FromArgb(75, button.ForeColor), 2 * scale))
            using (var arc = new Pen(button.ForeColor, 2 * scale) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                graphics.DrawEllipse(track, left, top, ring, ring);
                graphics.DrawArc(arc, left, top, ring, ring, angle, 105);
            }
            TextRenderer.DrawText(graphics, text, button.Font,
                new Rectangle(left + ring + gap, 0, textWidth, button.ClientSize.Height), button.ForeColor, flags);
        }
    }
}
