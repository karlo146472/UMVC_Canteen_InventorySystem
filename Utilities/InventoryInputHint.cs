using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal static class InventoryInputHint
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr parameter, string text);

        internal static void SetBarcode(TextBox input)
        {
            Set(input, "Scan or enter barcode", true);
            input.KeyDown += (sender, args) =>
            {
                // Keyboard scanners commonly send Enter after the barcode.
                if (args.KeyCode == Keys.Enter) args.SuppressKeyPress = true;
            };
        }

        internal static void Set(Control control, string hint, bool showWhileFocused = false)
        {
            int message = control is ComboBox ? 0x1703 : 0x1501;
            IntPtr displayWhileFocused = showWhileFocused && control is TextBox ? new IntPtr(1) : IntPtr.Zero;
            EventHandler applyHint = (sender, args) => SendMessage(control.Handle, message, displayWhileFocused, hint);
            control.HandleCreated += applyHint;
            if (control.IsHandleCreated) applyHint(control, EventArgs.Empty);
        }
    }
}
