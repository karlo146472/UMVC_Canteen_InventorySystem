using System.Drawing;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class PosSearchStyle
    {
        public static void Apply(Panel container, TextBox input, RoundedCorners corners, string hint)
        {
            container.SuspendLayout();
            container.BackColor = Color.White;
            container.BorderStyle = BorderStyle.None;

            var icon = new PictureBox
            {
                Image = Properties.Resources.PosSearchIcon,
                Location = new Point(14, 16),
                Size = new Size(19, 19),
                SizeMode = PictureBoxSizeMode.Zoom,
                TabStop = false
            };
            var shortcut = new Label
            {
                Location = new Point(container.ClientSize.Width - 42, 14),
                Size = new Size(27, 23),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Text = "F2",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(109, 100, 91),
                BackColor = Color.FromArgb(247, 245, 240)
            };

            input.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            input.Location = new Point(43, 15);
            input.Width = container.ClientSize.Width - 102;
            input.Anchor |= AnchorStyles.Right;
            input.BorderStyle = BorderStyle.None;
            input.Font = new Font("Segoe UI", 11F);
            input.AccessibleName = hint;
            InventoryInputHint.Set(input, hint, showWhileFocused: true);

            container.Controls.Add(icon);
            container.Controls.Add(shortcut);
            corners.SetCornerRadius(container, 10);
            corners.SetCornerRadius(shortcut, 8);
            container.ResumeLayout();
        }
    }
}
