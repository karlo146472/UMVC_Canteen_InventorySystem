using System;
using System.ComponentModel;
using System.Data.Common;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    internal sealed class AddCategoryDialog : Form
    {
        private readonly Container components = new Container();
        private readonly TextBox categoryName;
        private readonly TextBox description;
        private readonly Label feedback;

        internal int CategoryId { get; private set; }

        internal AddCategoryDialog()
        {
            Text = "Add category";
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = UiTheme.InputBackground;
            ForeColor = UiTheme.PrimaryDark;
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(500, 357);

            var corners = new RoundedCorners(components);
            corners.SetCardBorder(this, 16);
            Controls.Add(LabelAt("PRODUCT CATALOG", 23, 21, 9f, FontStyle.Bold, UiTheme.AccentBrown));
            Controls.Add(LabelAt(Text, 45, 40, 21f, FontStyle.Bold, UiTheme.PrimaryDark));
            categoryName = AddField(corners, "Category name *", 104, 43, 100, 0, false);
            InventoryInputHint.Set(categoryName, "e.g. Breakfast Meals", true);
            description = AddField(corners, "Description (optional)", 184, 65, 255, 1, true);

            feedback = LabelAt(string.Empty, 277, 22, 9.5f, FontStyle.Regular, Color.FromArgb(145, 52, 43));
            feedback.AccessibleName = "Validation message";
            Controls.Add(feedback);
            categoryName.TextChanged += (sender, args) => feedback.Text = string.Empty;
            description.TextChanged += (sender, args) => feedback.Text = string.Empty;

            var cancel = AddButton(corners, "Cancel", 237, 95, 2, false);
            cancel.DialogResult = DialogResult.Cancel;
            var add = AddButton(corners, "Add category", 344, 130, 3, true);
            add.Click += SaveCategory;
            AcceptButton = add;
            CancelButton = cancel;
            ActiveControl = categoryName;
        }

        private async void SaveCategory(object sender, EventArgs args)
        {
            try
            {
                string name = categoryName.Text;
                string details = description.Text;
                CategoryId = await ButtonLoading.RunAsync((Button)sender, "Saving…", () => CanteenStore.CreateCategory(name, details));
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException exception)
            {
                feedback.Text = exception.Message;
                categoryName.SelectAll();
                categoryName.Focus();
            }
            catch (InvalidOperationException exception)
            {
                feedback.Text = exception.Message;
            }
            catch (DbException)
            {
                feedback.Text = "Could not save the category. Try again.";
            }
        }

        private TextBox AddField(RoundedCorners corners, string label, int top, int height, int maxLength, int tabIndex, bool multiline)
        {
            Controls.Add(LabelAt(label, top, 23, 10f, FontStyle.Bold, UiTheme.PrimaryDark));
            var panel = new Panel { Location = new Point(26, top + 23), Size = new Size(448, height),
                BackColor = UiTheme.MainBackground, TabIndex = tabIndex };
            var input = new TextBox { AccessibleName = label, Location = new Point(12, 10), Size = new Size(424, height - 20),
                BackColor = UiTheme.MainBackground, ForeColor = UiTheme.PrimaryDark, BorderStyle = BorderStyle.None,
                MaxLength = maxLength, Multiline = multiline };
            panel.Controls.Add(input);
            Controls.Add(panel);
            corners.SetCardBorder(panel, 8);
            return input;
        }

        private Button AddButton(RoundedCorners corners, string text, int left, int width, int tabIndex, bool primary)
        {
            var button = new Button { Text = text, Location = new Point(left, 306), Size = new Size(width, 38), TabIndex = tabIndex,
                BackColor = primary ? UiTheme.PrimaryYellow : UiTheme.InputBackground, ForeColor = UiTheme.PrimaryDark,
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false };
            button.FlatAppearance.BorderColor = UiTheme.InputBorder;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            Controls.Add(button);
            corners.SetCornerRadius(button, 8);
            return button;
        }

        private Label LabelAt(string text, int top, int height, float size, FontStyle style, Color color) =>
            new Label { Location = new Point(26, top), Size = new Size(448, height), Text = text,
                Font = new Font(Font.FontFamily, size, style), ForeColor = color, UseCompatibleTextRendering = true };

        protected override void Dispose(bool disposing)
        {
            if (disposing) components.Dispose();
            base.Dispose(disposing);
        }
    }
}
