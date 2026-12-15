using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal interface IPageLoading
    {
        Task LoadPageAsync();
    }

    internal enum PageLayout
    {
        Table,
        Inventory,
        Register,
        Dashboard,
        Suppliers
    }

    internal static class PageLoading
    {
        internal static async void Show(Control host, UserControl page, string title, PageLayout layout = PageLayout.Table)
        {
            var loadingPage = page as IPageLoading;
            var placeholder = loadingPage == null ? null : new Placeholder(title, layout);

            host.SuspendLayout();
            try
            {
                foreach (Control old in host.Controls.Cast<Control>().ToArray()) old.Dispose();
                if (placeholder != null) host.Controls.Add(placeholder);
                page.Dock = DockStyle.Fill;
                page.Enabled = placeholder == null;
                host.Controls.Add(page);
                page.SendToBack();
                ContentOverflow.EnableFor(page);
            }
            finally
            {
                host.ResumeLayout(true);
            }

            if (placeholder == null) return;
            placeholder.Update();
            try
            {
                await loadingPage.LoadPageAsync();
                if (page.IsDisposed || placeholder.IsDisposed) return;
                page.Enabled = true;
                placeholder.Dispose();
            }
            catch (Exception exception)
            {
                if (placeholder.IsDisposed) return;
                page.Dispose();
                placeholder.Fail(exception.Message);
            }
        }

        private sealed class Placeholder : Control
        {
            private readonly string title;
            private readonly PageLayout layout;
            private readonly Timer animation;
            private string failure;
            private int frame;

            internal Placeholder(string title, PageLayout layout)
            {
                this.title = title;
                this.layout = layout;
                Dock = DockStyle.Fill;
                BackColor = UiTheme.MainBackground;
                AccessibleName = "Loading " + title;
                SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                animation = new Timer { Interval = 40 };
                animation.Tick += (sender, args) => { frame = (frame + 1) % 80; Invalidate(); };
                animation.Start();
            }

            internal void Fail(string message)
            {
                failure = message;
                AccessibleName = title + " could not be loaded";
                animation.Stop();
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int pad = LogicalToDeviceUnits(28);
                int width = ClientSize.Width - pad * 2;
                if (width < 1) return;

                using (var heading = new Font("Segoe UI", 24, FontStyle.Bold))
                using (var ink = new SolidBrush(UiTheme.MutedBrown))
                using (var surface = new SolidBrush(Color.FromArgb(255, 253, 249)))
                using (var block = new SolidBrush(Color.FromArgb(230, 224, 214)))
                using (var pulse = new SolidBrush(Color.FromArgb(223, 189, 110)))
                {
                    g.DrawString(title, heading, ink, pad, pad);
                    string status = failure == null ? "Loading…" : "Could not load this page. Select the tab to try again.";
                    g.DrawString(status, Font, ink, pad, pad + LogicalToDeviceUnits(50));
                    int y = pad + LogicalToDeviceUnits(78);
                    if (failure != null)
                    {
                        g.DrawString(failure, Font, ink, new RectangleF(pad, y, width, Math.Max(0, ClientSize.Height - y)));
                        return;
                    }

                    Bar(g, block, pad, y, width, 4);
                    float progressWidth = width * .19f;
                    float progress = 1 - Math.Abs(frame / 40f - 1);
                    Bar(g, pulse, pad + (width - progressWidth) * progress, y, progressWidth, 4);
                    y += LogicalToDeviceUnits(23);
                    int gap = LogicalToDeviceUnits(14);
                    if (layout == PageLayout.Dashboard || layout == PageLayout.Inventory)
                    {
                        float cardWidth = (width - gap * 3) / 4f;
                        for (int i = 0; i < 4; i++)
                        {
                            float x = pad + i * (cardWidth + gap);
                            Bar(g, surface, x, y, cardWidth, LogicalToDeviceUnits(90));
                            Bar(g, block, x + gap, y + gap, cardWidth * .45f, LogicalToDeviceUnits(10));
                            Bar(g, block, x + gap, y + gap * 3, cardWidth * .28f, LogicalToDeviceUnits(16));
                        }
                        y += LogicalToDeviceUnits(106);
                    }

                    int height = Math.Max(0, ClientSize.Height - y - pad);
                    if (layout == PageLayout.Register || layout == PageLayout.Dashboard)
                    {
                        float main = (width - gap) * .64f;
                        DrawTable(g, surface, block, pad, y, main, height, gap);
                        DrawTable(g, surface, block, pad + main + gap, y, width - main - gap, height, gap);
                    }
                    else if (layout == PageLayout.Suppliers)
                    {
                        int upper = (int)(Math.Max(0, height - gap) * .62f);
                        DrawTable(g, surface, block, pad, y, width, upper, gap);
                        DrawTable(g, surface, block, pad, y + upper + gap, width, height - upper - gap, gap);
                    }
                    else DrawTable(g, surface, block, pad, y, width, height, gap);
                }
            }

            private void DrawTable(Graphics g, Brush surface, Brush block, float x, int y, float width, int height, int padding)
            {
                Bar(g, surface, x, y, width, height);
                int rowHeight = LogicalToDeviceUnits(42);
                for (int row = 0; row < Math.Min(10, (height - padding) / rowHeight); row++)
                {
                    int top = y + padding + row * rowHeight;
                    Bar(g, block, x + padding, top, width * (row % 2 == 0 ? .34f : .25f), LogicalToDeviceUnits(12));
                    Bar(g, block, x + width * .57f, top, width * .16f, LogicalToDeviceUnits(12));
                    Bar(g, block, x + width * .81f, top, width * .12f, LogicalToDeviceUnits(12));
                }
            }

            private static void Bar(Graphics graphics, Brush brush, float x, float y, float width, float height)
            {
                if (width <= 0 || height <= 0) return;
                using (var path = RoundedCorners.Outline(new RectangleF(x, y, width, height), 8))
                    graphics.FillPath(brush, path);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) animation.Dispose();
                base.Dispose(disposing);
            }
        }
    }
}
