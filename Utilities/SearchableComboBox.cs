using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    internal class SearchableComboBox : ComboBox, IMessageFilter
    {
        private const int LeftButtonDown = 0x0201;
        private const int ShowDropDown = 0x014F;
        private ToolStripDropDown popup;
        private ToolStripControlHost host;
        private TextBox query;
        private ListBox matches;
        private Label empty;
        private Form owner;

        protected bool IsSearching => popup?.Visible == true;

        protected override void WndProc(ref Message message)
        {
            bool selectionOnly = DropDownStyle == ComboBoxStyle.DropDownList;
            if (!DesignMode && Enabled && DropDownStyle != ComboBoxStyle.Simple &&
                ((message.Msg == LeftButtonDown && (selectionOnly || ClickedArrow(message.LParam))) ||
                (message.Msg == ShowDropDown && message.WParam != IntPtr.Zero)))
            {
                OpenSearch(string.Empty);
                message.Result = new IntPtr(1);
                return;
            }

            base.WndProc(ref message);
        }

        private bool ClickedArrow(IntPtr location)
        {
            int x = unchecked((short)location.ToInt64());
            return RightToLeft == RightToLeft.Yes ? x < ArrowWidth : x >= ClientSize.Width - ArrowWidth;
        }

        private int ArrowWidth => SystemInformation.VerticalScrollBarWidth + LogicalToDeviceUnits(3);

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (IsSearching && DropDownStyle == ComboBoxStyle.DropDown)
            {
                switch (keyData)
                {
                    case Keys.Enter:
                        if (CommitChoice()) return true;
                        CloseSearch(false);
                        break;
                    case Keys.Escape:
                        CloseSearch(true);
                        return true;
                    case Keys.Up:
                    case Keys.Down:
                        MoveHighlight(keyData);
                        return true;
                    case Keys.Tab:
                    case Keys.Shift | Keys.Tab:
                        CloseSearch(false);
                        break;
                }
            }

            if (DropDownStyle != ComboBoxStyle.Simple &&
                (keyData == Keys.F4 || keyData == (Keys.Alt | Keys.Down) || keyData == (Keys.Control | Keys.F) ||
                (DropDownStyle == ComboBoxStyle.DropDownList && keyData == Keys.Space)))
            {
                OpenSearch(string.Empty);
                return true;
            }

            return base.ProcessCmdKey(ref message, keyData);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (DropDownStyle == ComboBoxStyle.DropDownList && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                OpenSearch(char.IsWhiteSpace(e.KeyChar) ? string.Empty : e.KeyChar.ToString());
            }

            base.OnKeyPress(e);
        }

        protected override void OnTextUpdate(EventArgs e)
        {
            base.OnTextUpdate(e);
            if (DropDownStyle != ComboBoxStyle.DropDown || Items.Count == 0) return;

            if (!IsSearching)
            {
                ShowMatches(Text);
                return;
            }
            RefreshMatches(Text);
        }

        private void OpenSearch(string initialText)
        {
            if (!IsHandleCreated || !Visible || !Enabled) return;
            if (IsSearching)
            {
                CloseSearch(true);
                return;
            }

            if (DropDownStyle == ComboBoxStyle.DropDownList)
            {
                if (query == null) CreateInlineEditor();
                query.Font = Font;
                int inset = LogicalToDeviceUnits(3);
                query.Bounds = new Rectangle(RightToLeft == RightToLeft.Yes ? ArrowWidth : inset,
                    Math.Max(1, (ClientSize.Height - query.PreferredHeight) / 2),
                    Math.Max(1, ClientSize.Width - ArrowWidth - inset), query.PreferredHeight);
                query.BackColor = BackColor;
                query.ForeColor = ForeColor;
                query.AccessibleName = AccessibleName ?? Name;
                query.Text = initialText.Length == 0 ? Text : initialText;
                query.Show();
                query.BringToFront();
                query.Focus();
                if (initialText.Length == 0) query.SelectAll();
                else query.SelectionStart = query.TextLength;
            }
            else
            {
                Focus();
                SelectAll();
            }

            ShowMatches(initialText);
        }

        private void CreateInlineEditor()
        {
            query = new TextBox { BorderStyle = BorderStyle.None, Visible = false, TabStop = false };
            query.TextChanged += (sender, args) =>
            {
                if (IsSearching) RefreshMatches(query.Text);
            };
            query.PreviewKeyDown += (sender, args) =>
            {
                if (args.KeyCode == Keys.Enter || args.KeyCode == Keys.Escape || args.KeyCode == Keys.Tab ||
                    args.KeyCode == Keys.Up || args.KeyCode == Keys.Down)
                    args.IsInputKey = true;
            };
            query.KeyDown += HandleSearchKey;
            Controls.Add(query);
        }

        private void ShowMatches(string search)
        {
            if (!IsHandleCreated || !Visible || !Enabled) return;
            if (popup == null) CreatePopup();

            var workingArea = Screen.FromControl(this).WorkingArea;
            var anchor = RectangleToScreen(ClientRectangle);
            int width = Math.Min(workingArea.Width, Math.Max(DropDownWidth, LogicalToDeviceUnits(210)));
            int visibleRows = Math.Max(1, Math.Min(8, Items.Count));
            int preferredHeight = LogicalToDeviceUnits(4) + matches.ItemHeight * visibleRows;
            int roomBelow = workingArea.Bottom - anchor.Bottom;
            int roomAbove = anchor.Top - workingArea.Top;
            bool showAbove = roomBelow < preferredHeight && roomAbove > roomBelow;
            int height = Math.Min(preferredHeight, Math.Max(matches.ItemHeight, showAbove ? roomAbove : roomBelow));
            host.Size = new Size(width, height);
            int left = Math.Max(workingArea.Left, Math.Min(anchor.Left, workingArea.Right - width));
            int top = showAbove ? anchor.Top - height : anchor.Bottom;
            RefreshMatches(search);
            popup.Show(this, PointToClient(new Point(left, top)));
            if (!IsSearching)
            {
                query?.Hide();
                return;
            }

            Application.AddMessageFilter(this);
            owner = FindForm();
            if (owner != null) owner.Deactivate += OwnerDeactivated;
        }

        private void CreatePopup()
        {
            popup = new ToolStripDropDown
            {
                AutoSize = true,
                AutoClose = false,
                Padding = Padding.Empty,
                Font = Font
            };
            popup.Closed += (sender, args) =>
            {
                Application.RemoveMessageFilter(this);
                if (owner != null) owner.Deactivate -= OwnerDeactivated;
                owner = null;
                query?.Hide();
            };
            var surface = new Panel { BackColor = UiTheme.InputBorder, Padding = new Padding(1), Font = Font };

            matches = new ListBox
            {
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                IntegralHeight = false,
                AccessibleName = "Matching choices"
            };
            matches.MouseClick += (sender, args) =>
            {
                if (args.Button == MouseButtons.Left && matches.IndexFromPoint(args.Location) >= 0)
                    CommitChoice();
            };
            empty = new Label
            {
                Dock = DockStyle.Fill,
                Text = "No matches",
                AccessibleRole = AccessibleRole.Alert,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(LogicalToDeviceUnits(8), 0, 0, 0),
                BackColor = UiTheme.MainBackground,
                ForeColor = UiTheme.MutedBrown
            };
            matches.PreviewKeyDown += (sender, args) =>
            {
                if (args.KeyCode == Keys.Enter || args.KeyCode == Keys.Escape || args.KeyCode == Keys.Tab)
                    args.IsInputKey = true;
            };
            matches.KeyDown += HandleSearchKey;

            surface.Controls.Add(matches);
            surface.Controls.Add(empty);
            host = new ToolStripControlHost(surface) { AutoSize = false, Margin = Padding.Empty, Padding = Padding.Empty };
            popup.Items.Add(host);
        }

        private void RefreshMatches(string search)
        {
            search = search.Trim();
            var comparer = CultureInfo.CurrentCulture.CompareInfo;
            matches.BeginUpdate();
            try
            {
                matches.Items.Clear();
                int selectedMatch = -1;
                for (int index = 0; index < Items.Count; index++)
                {
                    object item = Items[index];
                    string label = GetItemText(item);
                    if (search.Length > 0 && comparer.IndexOf(label, search,
                        CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) < 0) continue;

                    int match = matches.Items.Add(new Choice(index, item, label));
                    if ((search.Length == 0 && index == SelectedIndex) ||
                        (search.Length > 0 && comparer.Compare(label, search, CompareOptions.IgnoreCase) == 0))
                        selectedMatch = match;
                }

                bool hasMatches = matches.Items.Count != 0;
                if (hasMatches) matches.SelectedIndex = Math.Max(0, selectedMatch);
                matches.Visible = hasMatches;
                empty.Visible = !hasMatches;
            }
            finally
            {
                matches.EndUpdate();
            }
        }

        private void HandleSearchKey(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    CloseSearch(true);
                    break;
                case Keys.Enter:
                    CommitChoice();
                    break;
                case Keys.Tab:
                    CloseSearch(true);
                    FindForm()?.SelectNextControl(this, !e.Shift, true, true, true);
                    break;
                case Keys.Up:
                case Keys.Down:
                    if (sender != query) return;
                    MoveHighlight(e.KeyCode);
                    break;
                default:
                    return;
            }

            e.SuppressKeyPress = true;
        }

        private void MoveHighlight(Keys key)
        {
            if (matches.Items.Count > 0)
                matches.SelectedIndex = Math.Max(0, Math.Min(matches.Items.Count - 1,
                    matches.SelectedIndex + (key == Keys.Down ? 1 : -1)));
        }

        protected bool CommitChoice()
        {
            if (!(matches.SelectedItem is Choice choice)) return false;
            int index = choice.Index < Items.Count && Equals(choice.Item, Items[choice.Index])
                ? choice.Index : Items.IndexOf(choice.Item);
            if (index < 0)
            {
                RefreshMatches(query?.Text ?? Text);
                return false;
            }

            CloseSearch(true);
            SelectedIndex = index;
            OnSelectionChangeCommitted(EventArgs.Empty);
            return true;
        }

        private void OwnerDeactivated(object sender, EventArgs e)
        {
            var form = owner;
            if (form == null || !form.IsHandleCreated) return;

            form.BeginInvoke((MethodInvoker)(() =>
            {
                if (IsSearching && owner == form && !form.ContainsFocus && !popup.ContainsFocus)
                    CloseSearch(false);
            }));
        }

        bool IMessageFilter.PreFilterMessage(ref Message message)
        {
            const int rightButtonDown = 0x0204;
            const int middleButtonDown = 0x0207;
            const int nonClientLeftButtonDown = 0x00A1;
            switch (message.Msg)
            {
                case LeftButtonDown:
                case rightButtonDown:
                case middleButtonDown:
                case nonClientLeftButtonDown:
                    var target = FromChildHandle(message.HWnd);
                    if (target == null || (target != this && target != popup && !Contains(target) && !popup.Contains(target)))
                        CloseSearch(false);
                    break;
            }

            return false;
        }

        protected void CloseSearch(bool restoreFocus)
        {
            popup?.Close();
            if (restoreFocus && CanFocus) Focus();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            if (!Enabled) CloseSearch(false);
            base.OnEnabledChanged(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if (!Visible) CloseSearch(false);
            base.OnVisibleChanged(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CloseSearch(false);
                popup?.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class Choice
        {
            internal Choice(int index, object item, string label)
            {
                Index = index;
                Item = item;
                this.label = label;
            }

            internal int Index { get; }
            internal object Item { get; }
            private readonly string label;

            public override string ToString() => label;
        }
    }
}
