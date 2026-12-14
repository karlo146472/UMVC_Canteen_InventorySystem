using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class ClerkMainForm : Form
    {
        private readonly Dictionary<Button, Image> navigationIcons = new Dictionary<Button, Image>();
        private readonly Dictionary<(float, FontStyle), Font> bundledFonts = new Dictionary<(float, FontStyle), Font>();
        private PrivateFontCollection poppinsFonts;
        private UserControl currentPage;
        private Bitmap activeIcon;

        public ClerkMainForm()
        {
            InitializeComponent();
            if (Repositories.CanteenStore.CurrentUser != null) lblClerkName.Text = Repositories.CanteenStore.CurrentUser.Name;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && currentPage == null)
            {
                ApplyBundledFonts();
                navigationIcons.Add(btnInventory, btnInventory.Image);
                navigationIcons.Add(btnStockLevels, btnStockLevels.Image);
                navigationIcons.Add(btnReports, btnReports.Image);
                Disposed += ReleaseSidebarResources;

                LoadUserControl(new ucClerkInventory());
                SetActiveButton(btnInventory);
            }

            base.OnLoad(e);
        }

        // Replace the previous page with a control hosted inside the same window.
        private void LoadUserControl(UserControl userControl)
        {
            if (currentPage != null)
            {
                pnlContent.Controls.Remove(currentPage);
                currentPage.Dispose();
            }

            userControl.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(userControl);
            ContentOverflow.EnableFor(userControl);
            currentPage = userControl;
        }

        // Restore the original icons before tinting the newly selected icon.
        private void SetActiveButton(Button selectedButton)
        {
            foreach (var entry in navigationIcons)
            {
                entry.Key.BackColor = UiTheme.PrimaryDark;
                entry.Key.ForeColor = lblSystemName.ForeColor;
                entry.Key.Image = entry.Value;
            }

            activeIcon?.Dispose();
            activeIcon = TintIcon(navigationIcons[selectedButton], UiTheme.PrimaryDark);
            selectedButton.BackColor = UiTheme.PrimaryYellow;
            selectedButton.ForeColor = UiTheme.PrimaryDark;
            selectedButton.Image = activeIcon;
        }

        private static Bitmap TintIcon(Image image, Color color)
        {
            var tinted = new Bitmap(image.Width, image.Height);
            // Replace RGB while preserving each pixel's transparency.
            var matrix = new ColorMatrix
            {
                Matrix00 = 0, Matrix11 = 0, Matrix22 = 0,
                Matrix40 = color.R / 255f, Matrix41 = color.G / 255f, Matrix42 = color.B / 255f
            };
            using (var graphics = Graphics.FromImage(tinted))
            using (var attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(matrix);
                graphics.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height),
                    0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }

            return tinted;
        }

        // Use the bundled Poppins faces when the requested weight isn't installed.
        private void ApplyBundledFonts()
        {
            string folder = Path.Combine(Application.StartupPath, "Resources", "fonts");
            string regular = Path.Combine(folder, "Poppins-Regular.ttf");
            string bold = Path.Combine(folder, "Poppins-Bold.ttf");
            if (!File.Exists(regular) || !File.Exists(bold))
                return;

            poppinsFonts = new PrivateFontCollection();
            poppinsFonts.AddFontFile(regular);
            poppinsFonts.AddFontFile(bold);

            ApplyPoppins(this, "Poppins", FontStyle.Regular);
            ApplyPoppins(lblSystemName, "Poppins", FontStyle.Bold);
            ApplyPoppins(lblSystemDescription, "Poppins", FontStyle.Regular);
            ApplyPoppins(lblWorkspace, "Poppins SemiBold", FontStyle.Bold);
            ApplyPoppins(btnInventory, "Poppins Medium", FontStyle.Regular);
            ApplyPoppins(btnStockLevels, "Poppins Medium", FontStyle.Regular);
            ApplyPoppins(btnReports, "Poppins Medium", FontStyle.Regular);
            ApplyPoppins(lblClerkName, "Poppins SemiBold", FontStyle.Bold);
            ApplyPoppins(lblClerkRole, "Poppins", FontStyle.Regular);
        }

        internal void ApplyPoppins(Control control, string family, FontStyle fallbackStyle)
        {
            if (poppinsFonts == null || string.Equals(control.Font.Name, family, StringComparison.OrdinalIgnoreCase))
                return;

            var key = (control.Font.SizeInPoints, fallbackStyle);
            if (!bundledFonts.TryGetValue(key, out Font font))
            {
                font = new Font(poppinsFonts.Families[0], key.Item1, fallbackStyle);
                bundledFonts.Add(key, font);
            }

            control.Font = font;
        }

        private void ReleaseSidebarResources(object sender, EventArgs e)
        {
            activeIcon?.Dispose();
            foreach (var font in bundledFonts.Values)
                font.Dispose();
            poppinsFonts?.Dispose();
        }

        // Share the background shade across Clerk dialogs. Disposing it restores the owner.
        internal static DialogResult ShowDimmedDialog(Form owner, Form dialog)
        {
            ContentOverflow.EnableFor(dialog);
            if (owner == null)
                return dialog.ShowDialog();

            using (var shade = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Bounds = owner.RectangleToScreen(owner.ClientRectangle),
                BackColor = Color.Black,
                Opacity = 0.38
            })
            {
                shade.Show(owner);
                shade.Enabled = false;
                return dialog.ShowDialog(owner);
            }
        }

        private void ClerkProfile_Click(object sender, EventArgs e)
        {
            using (var dialog = new Logout { StartPosition = FormStartPosition.CenterParent })
            {
                if (ShowDimmedDialog(this, dialog) != DialogResult.Yes)
                    return;
            }

            Close();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucClerkInventory());
            SetActiveButton(btnInventory);
        }

        private void btnStockLevels_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucClerkStockLevels());
            SetActiveButton(btnStockLevels);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucClerkReports());
            SetActiveButton(btnReports);
        }
    }
}
