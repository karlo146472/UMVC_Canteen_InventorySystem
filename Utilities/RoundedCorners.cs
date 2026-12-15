using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Utilities
{
    [ProvideProperty("CornerRadius", typeof(Control))]
    public sealed class RoundedCorners : Component, IExtenderProvider
    {
        private static readonly Color CardBorderColor = Color.FromArgb(224, 221, 214);
        private readonly Dictionary<Control, int> radii = new Dictionary<Control, int>();
        private readonly HashSet<Control> cards = new HashSet<Control>();

        public RoundedCorners(IContainer container)
        {
            container?.Add(this);
        }

        public bool CanExtend(object target)
        {
            return target is Panel || target is Button || target is Label || target is Form || target is DataGridView;
        }

        [Category("Appearance")]
        [Description("Corner radius in pixels at 96 DPI.")]
        [DefaultValue(0)]
        public int GetCornerRadius(Control control)
        {
            int radius;
            return radii.TryGetValue(control, out radius) ? radius : 0;
        }

        public void SetCornerRadius(Control control, int radius)
        {
            if (control == null)
                return;

            if (radius < 0)
                throw new ArgumentOutOfRangeException(nameof(radius));
            cards.Remove(control);

            if (radii.Remove(control))
            {
                control.SizeChanged -= RefreshShape;
                control.HandleCreated -= RefreshShape;
                control.DpiChangedAfterParent -= RefreshShape;
                control.Paint -= PaintCorners;
                control.Disposed -= ForgetControl;
            }
            if (radius > 0)
            {
                radii.Add(control, radius);
                control.SizeChanged += RefreshShape;
                control.HandleCreated += RefreshShape;
                control.DpiChangedAfterParent += RefreshShape;
                control.Paint += PaintCorners;
                control.Disposed += ForgetControl;
            }
            RefreshShape(control, EventArgs.Empty);
        }

        internal void SetCardBorder(Control control, int radius)
        {
            SetCornerRadius(control, radius);
            if (control != null && radius > 0)
                cards.Add(control);
        }

        private void ForgetControl(object sender, EventArgs e)
        {
            var control = (Control)sender;
            radii.Remove(control);
            cards.Remove(control);
        }

        internal static GraphicsPath Outline(RectangleF bounds, float radius)
        {
            float diameter = Math.Min(2 * radius, Math.Min(bounds.Width, bounds.Height));
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void RefreshShape(object sender, EventArgs e)
        {
            var control = (Control)sender;
            float radius = GetCornerRadius(control) * control.DeviceDpi / 96f;
            if (radius == 0 || control.Width <= 0 || control.Height <= 0)
            {
                control.Region = null;
            }
            else
            {
                // Leave room for the blended edge inside the native window region.
                RectangleF clip = control.ClientRectangle;
                float edge = control is Form ? 0f : 2f;
                clip.Inflate(edge, edge);
                using (var path = Outline(clip, radius + edge))
                    control.Region = new Region(path);
            }
            control.Invalidate();
        }

        private void PaintCorners(object sender, PaintEventArgs e)
        {
            var control = (Control)sender;
            if (control.ClientSize.Width < 2 || control.ClientSize.Height < 2)
                return;

            float radius = GetCornerRadius(control) * control.DeviceDpi / 96f;
            var graphics = e.Graphics;
            var state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                var button = control as Button;
                if (button != null && button.FlatAppearance.BorderSize == 1)
                {
                    var bounds = new RectangleF(0.5f, 0.5f, control.Width - 1, control.Height - 1);
                    using (var outline = Outline(bounds, Math.Max(0.5f, radius - 0.5f)))
                    using (var pen = new Pen(button.FlatAppearance.BorderColor))
                        graphics.DrawPath(pen, outline);
                }

                // Blend only the outside of the curve over the control's native paint.
                if (control.Parent != null)
                {
                    using (var corners = Outline(control.ClientRectangle, radius))
                    using (var brush = new SolidBrush(control.Parent.BackColor))
                    {
                        var outside = control.ClientRectangle;
                        outside.Inflate(2, 2);
                        corners.AddRectangle(outside);
                        corners.FillMode = FillMode.Alternate;
                        graphics.FillPath(brush, corners);
                    }
                }

                if (cards.Contains(control))
                {
                    float width = Math.Max(1, control.LogicalToDeviceUnits(1));
                    var bounds = (RectangleF)control.ClientRectangle;
                    bounds.Inflate(-width / 2, -width / 2);
                    if (bounds.Width > 0 && bounds.Height > 0)
                    {
                        using (var outline = Outline(bounds, Math.Max(0.5f, radius - width / 2)))
                        using (var pen = new Pen(CardBorderColor, width))
                            graphics.DrawPath(pen, outline);
                    }
                }
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                foreach (var control in new List<Control>(radii.Keys))
                    SetCornerRadius(control, 0);
            base.Dispose(disposing);
        }
    }
}
