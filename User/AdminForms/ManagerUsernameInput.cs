using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    internal sealed class ManagerUsernameInput : SearchableComboBox
    {
        private LinkLabel caption;
        private Label feedback;
        private TextBox pin;
        private Action updateApprovalState;
        private bool lookingUp;
        private bool updatingInput;
        private readonly Dictionary<string, CanteenStore.ManagerIdentity> managers =
            new Dictionary<string, CanteenStore.ManagerIdentity>(StringComparer.OrdinalIgnoreCase);

        internal ManagerUsernameInput()
        {
            DropDownStyle = ComboBoxStyle.DropDown;
            FlatStyle = FlatStyle.Flat;
            Sorted = true;
        }

        internal CanteenStore.ManagerIdentity MatchedManager { get; private set; }

        internal void Connect(LinkLabel caption, Label feedback, TextBox pin, Action updateApprovalState)
        {
            this.caption = caption;
            this.feedback = feedback;
            this.pin = pin;
            this.updateApprovalState = updateApprovalState;
            caption.LinkClicked += (sender, args) => ClearUsername();
            FindForm().Shown += LoadManagerNames;
            ClearUsername(focus: false);
        }

        private void ClearUsername(bool focus = true)
        {
            if (lookingUp) return;
            SelectedIndex = -1;
            Text = string.Empty;
            SetManager(null);
            if (focus) Focus();
        }

        private void SetManager(CanteenStore.ManagerIdentity manager)
        {
            bool changed = MatchedManager?.UserId != manager?.UserId;
            MatchedManager = manager;
            AccessibleName = "Manager username";
            const string prefix = "Manager username  ·  ";
            const string clear = "Clear";
            caption.Text = prefix + (manager == null ? "Type or choose" : clear);
            caption.LinkArea = manager == null ? new LinkArea(0, 0) : new LinkArea(prefix.Length, clear.Length);
            caption.TabStop = manager != null;
            if (changed) pin.Clear();
            pin.Enabled = manager != null;
            feedback.Text = string.Empty;
            updateApprovalState();
        }

        private async void LoadManagerNames(object sender, EventArgs e)
        {
            try
            {
                var accounts = await Task.Run(CanteenStore.ActiveManagers);
                if (IsDisposed || Disposing) return;

                string text = Text;
                int selectionStart = SelectionStart;
                int selectionLength = SelectionLength;
                updatingInput = true;
                BeginUpdate();
                try
                {
                    foreach (var manager in accounts) managers[manager.Username] = manager;
                    Items.AddRange(accounts.Select(manager => manager.Username).Where(name => !Items.Contains(name)).Cast<object>().ToArray());
                    if (MatchedManager != null)
                        SelectedItem = MatchedManager.Username;
                    else if (Text != text)
                    {
                        Text = text;
                        Select(selectionStart, selectionLength);
                    }
                }
                finally
                {
                    EndUpdate();
                    updatingInput = false;
                }
                if (!lookingUp && MatchedManager == null && managers.TryGetValue(Text.Trim(), out var typedManager))
                    SetManager(typedManager);
            }
            catch (DbException)
            {
                if (!IsDisposed && !Disposing && MatchedManager == null && string.IsNullOrEmpty(feedback.Text))
                    feedback.Text = "Manager list unavailable. Type a username and press Enter.";
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (updatingInput || caption == null) return;
            if (MatchedManager != null && string.Equals(Text, MatchedManager.Username, StringComparison.Ordinal)) return;
            managers.TryGetValue(Text.Trim(), out var manager);
            SetManager(manager);
        }

        protected override void OnSelectionChangeCommitted(EventArgs e)
        {
            base.OnSelectionChangeCommitted(e);
            if (SelectedItem is string username && managers.TryGetValue(username, out var manager))
                SetManager(manager);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.Enter || DroppedDown) return base.ProcessCmdKey(ref msg, keyData);
            if (IsSearching)
            {
                if (CommitChoice())
                {
                    if (MatchedManager != null) pin.Focus();
                    return true;
                }
                CloseSearch(false);
            }
            if (MatchedManager != null)
                pin.Focus();
            else if (!lookingUp)
                ResolveManager();
            return true;
        }

        private async void ResolveManager()
        {
            string input = Text.Trim();
            if (input.Length == 0 || input.Length > 80 || input.Any(char.IsControl))
            {
                feedback.Text = "Type a manager username or choose one from the list.";
                return;
            }

            lookingUp = true;
            SetManager(null);
            Enabled = false;
            feedback.Text = "Looking up manager…";
            try
            {
                var manager = await Task.Run(() => CanteenStore.FindManager(input));
                if (IsDisposed || Disposing) return;
                if (manager == null)
                    ShowLookupError("No active manager matches that username. Check it or choose one from the list.");
                else
                    ShowMatchedManager(manager);
            }
            catch (DbException) { ShowLookupError("Could not look up the manager. Press Enter to retry."); }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    if (MatchedManager == null) SelectAll();
                    Enabled = true;
                    if (MatchedManager == null) Focus();
                    updateApprovalState();
                }
                lookingUp = false;
            }
        }

        private void ShowMatchedManager(CanteenStore.ManagerIdentity manager)
        {
            updatingInput = true;
            try
            {
                managers[manager.Username] = manager;
                if (!Items.Contains(manager.Username)) Items.Add(manager.Username);
                SelectedItem = manager.Username;
            }
            finally
            {
                updatingInput = false;
            }
            SetManager(manager);
            pin.Focus();
        }

        private void ShowLookupError(string message)
        {
            if (IsDisposed || Disposing) return;
            feedback.Text = message;
        }
    }
}
