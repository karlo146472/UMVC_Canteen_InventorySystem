using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem
{
    public class SalesChart : Control
    {
        private readonly float[] barHeights =
        {
            56, 130, 71, 94, 144,
            113, 16, 51, 94, 113
        };

        private readonly Color yellow = Color.FromArgb(232, 233, 124);
        private readonly Color orange = Color.FromArgb(255, 181, 143);

        public SalesChart()
        {
            DoubleBuffered = true;
            BackColor = Color.FromArgb(250, 248, 232);
            Size = new Size(610, 217);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float scaleX = Width / 610f;
            float scaleY = Height / 217f;

            g.ScaleTransform(scaleX, scaleY);

            // Outer background
            g.Clear(Color.FromArgb(250, 248, 232));

            // White chart background
            using (SolidBrush white = new SolidBrush(Color.White))
            {
                g.FillRectangle(white, 4, 11, 602, 201);
            }

            // Chart border
            using (Pen border = new Pen(Color.FromArgb(230, 228, 214), 1))
            {
                g.DrawRectangle(border, 4, 11, 602, 201);
            }

            // Title
            using (Font titleFont = new Font("Arial", 10))
            using (SolidBrush titleBrush = new SolidBrush(Color.Black))
            {
                g.DrawString("Sales by product",
                    titleFont, titleBrush, 10, 20);
            }

            // Blue title underline
            using (Pen blueLine = new Pen(
                Color.FromArgb(0, 173, 181), 2))
            {
                g.DrawLine(blueLine, 10, 31, 101, 31);
            }

            // Daily selector
            Rectangle dailyButton = new Rectangle(534, 24, 62, 18);

            using (SolidBrush gray = new SolidBrush(
                Color.FromArgb(220, 220, 220)))
            {
                g.FillRectangle(gray, dailyButton);
            }

            using (Font dailyFont = new Font("Arial", 8))
            using (SolidBrush textBrush = new SolidBrush(Color.Gray))
            {
                StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                g.DrawString("Daily", dailyFont,
                    textBrush, dailyButton, format);
            }

            // Bar chart
            float startX = 62;
            float barWidth = 45;
            float gap = 8;
            float bottom = 196;

            for (int i = 0; i < barHeights.Length; i++)
            {
                float x = startX + i * (barWidth + gap);
                float height = barHeights[i];
                float y = bottom - height;

                RectangleF bar = new RectangleF(
                    x, y, barWidth, height);

                Color barColor = (i % 2 == 0)
                    ? yellow
                    : orange;

                using (SolidBrush brush = new SolidBrush(barColor))
                {
                    g.FillRectangle(brush, bar);
                }
            }
        }
    }
}