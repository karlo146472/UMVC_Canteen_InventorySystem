using System.Drawing;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal sealed class CredentialDialog : Form
    {
        private readonly TextBox first = new TextBox { Dock = DockStyle.Top };
        private readonly TextBox second = new TextBox { Dock = DockStyle.Top, UseSystemPasswordChar = true };

        internal string First => first.Text;
        internal string Second => second.Text;

        internal CredentialDialog(string title, string firstLabel, string secondLabel = null, bool firstSecret = false)
        {
            Text = title;
            ClientSize = new Size(360, secondLabel == null ? 114 : 165);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = MaximizeBox = false;
            first.UseSystemPasswordChar = firstSecret;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(12) };
            layout.Controls.Add(new Label { Text = firstLabel, AutoSize = true });
            layout.Controls.Add(first);
            if (secondLabel != null)
            {
                layout.Controls.Add(new Label { Text = secondLabel, AutoSize = true });
                layout.Controls.Add(second);
            }
            var buttons = new FlowLayoutPanel { AutoSize = true };
            var confirm = new Button { Text = "Continue", DialogResult = DialogResult.OK, AutoSize = true };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
            buttons.Controls.Add(confirm);
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons);
            Controls.Add(layout);
            AcceptButton = confirm;
            CancelButton = cancel;
        }
    }
}
