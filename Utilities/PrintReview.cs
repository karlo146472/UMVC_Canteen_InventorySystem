using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class PrintReview
    {
        internal static async Task<bool> PrintAsync(Button button, PrintDocument document, Func<string> preparePaper = null)
        {
            using (var settings = new PrintDialog { Document = document, UseEXDialog = true })
            {
                if (settings.ShowDialog(button) != DialogResult.OK) return false;
            }

            var preview = await ButtonLoading.RunAsync(button, "Preparing preview…", () =>
            {
                string paperNotice = preparePaper?.Invoke();
                return (Pages: RenderPages(document), Notice: paperNotice);
            });
            try
            {
                if (!Confirm(button, document.PrinterSettings.PrinterName, preview.Pages, preview.Notice)) return false;
            }
            finally
            {
                DisposePages(preview.Pages);
            }

            document.PrintController = new StandardPrintController();
            await ButtonLoading.RunAsync(button, "Printing…", document.Print);
            return true;
        }

        private static PreviewPageInfo[] RenderPages(PrintDocument document)
        {
            var original = document.PrintController;
            var preview = new PreviewPrintController { UseAntiAlias = true };
            try
            {
                document.PrintController = preview;
                document.Print();
                var pages = preview.GetPreviewPageInfo();
                if (pages.Length == 0)
                    throw new InvalidOperationException("There are no pages to print.");
                return pages;
            }
            catch
            {
                DisposePages(preview.GetPreviewPageInfo());
                throw;
            }
            finally
            {
                document.PrintController = original;
            }
        }

        private static bool Confirm(IWin32Window owner, string printer, PreviewPageInfo[] pages, string paperNotice)
        {
            using (var dialog = new Form
            {
                Text = "Print preview — " + printer,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(850, 660),
                MinimumSize = new Size(590, 390),
                ShowInTaskbar = false,
                AutoScaleMode = AutoScaleMode.Dpi
            })
            {
                var previous = new Button { Text = "Previous", AutoSize = true };
                var next = new Button { Text = "Next", AutoSize = true };
                var caption = new Label { AutoSize = true, Margin = new Padding(10, 8, 10, 0) };
                var actualSize = new CheckBox { Text = "Actual size", AutoSize = true, Margin = new Padding(10, 8, 10, 0) };
                var print = new Button { Text = "Print now", AutoSize = true, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
                var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = false, Padding = new Padding(6) };
                toolbar.Controls.AddRange(new Control[] { previous, caption, next, actualSize, print, cancel });
                var viewport = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = SystemColors.AppWorkspace };
                var pageImage = new PictureBox { SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.White };
                viewport.Controls.Add(pageImage);
                dialog.Controls.Add(viewport);
                if (!string.IsNullOrEmpty(paperNotice))
                {
                    dialog.Controls.Add(new Label
                    {
                        Text = paperNotice,
                        Dock = DockStyle.Bottom,
                        Height = dialog.LogicalToDeviceUnits(34),
                        Padding = new Padding(dialog.LogicalToDeviceUnits(12), 0, 0, 0),
                        TextAlign = ContentAlignment.MiddleLeft
                    });
                }
                dialog.Controls.Add(toolbar);
                dialog.CancelButton = cancel;

                int pageIndex = 0;
                void SizePage()
                {
                    var paper = pages[pageIndex].PhysicalSize;
                    int padding = dialog.LogicalToDeviceUnits(12);
                    double scale = actualSize.Checked
                        ? dialog.LogicalToDeviceUnits(96) / 100.0
                        : Math.Min((double)(viewport.ClientSize.Width - 2 * padding) / paper.Width,
                            (double)(viewport.ClientSize.Height - 2 * padding) / paper.Height);
                    int width = Math.Max(1, (int)(paper.Width * scale));
                    int height = Math.Max(1, (int)(paper.Height * scale));
                    var scroll = viewport.AutoScrollPosition;
                    pageImage.SetBounds(Math.Max(padding, (viewport.ClientSize.Width - width) / 2) + scroll.X,
                        Math.Max(padding, (viewport.ClientSize.Height - height) / 2) + scroll.Y, width, height);
                }

                void DisplayPage()
                {
                    var page = pages[pageIndex];
                    pageImage.Image = page.Image;
                    caption.Text = $"Page {pageIndex + 1} of {pages.Length}";
                    previous.Enabled = pageIndex > 0;
                    next.Enabled = pageIndex < pages.Length - 1;
                    viewport.AutoScrollPosition = Point.Empty;
                    viewport.AutoScroll = actualSize.Checked;
                    SizePage();
                }

                previous.Click += (sender, args) => { pageIndex--; DisplayPage(); };
                next.Click += (sender, args) => { pageIndex++; DisplayPage(); };
                actualSize.CheckedChanged += (sender, args) => DisplayPage();
                viewport.Resize += (sender, args) => SizePage();
                DisplayPage();
                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }

        private static void DisposePages(PreviewPageInfo[] pages)
        {
            foreach (var page in pages)
                page.Image.Dispose();
        }
    }
}
