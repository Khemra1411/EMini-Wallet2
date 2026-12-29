using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMini_Wallet
{
    public class AlertsList : Control
    {
        private class Item { public bool IsIn; public required string Title, Date, Amount; }
        private readonly List<Item> items = new List<Item>();
        private const int RowHeight = 56;

        public AlertsList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        public void Clear() { items.Clear(); Invalidate(); }

        public void AddAlert(bool isIn, string title, string date, string amount)
        {
            items.Add(new Item { IsIn = isIn, Title = title, Date = date, Amount = amount });
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            bool dark = WalletTheme.IsDark(this);
            var text = dark ? WalletTheme.Text : Color.FromArgb(30, 36, 50);
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                int y = i * RowHeight;

                if (i < items.Count - 1)
                    using (var pen = new Pen(dark ? WalletTheme.Line : Color.FromArgb(235, 238, 243)))
                        g.DrawLine(pen, 0, y + RowHeight - 1, Width, y + RowHeight - 1);

                int d = 34;
                var circle = new Rectangle(8, y + (RowHeight - d) / 2, d, d);
                using (var fill = new SolidBrush(it.IsIn ? Color.FromArgb(230, 248, 241)
                                                         : Color.FromArgb(240, 243, 248)))
                    g.FillEllipse(fill, circle);

                int cx = circle.X + d / 2, cy = circle.Y + d / 2;
                using (var pen = new Pen(it.IsIn ? Color.FromArgb(13, 122, 85)
                                                 : Color.FromArgb(70, 85, 110), 1.8f))
                {
                    int s = it.IsIn ? 1 : -1;
                    g.DrawLine(pen, cx, cy - 6 * s, cx, cy + 6 * s);
                    g.DrawLine(pen, cx - 4, cy + 2 * s, cx, cy + 6 * s);
                    g.DrawLine(pen, cx + 4, cy + 2 * s, cx, cy + 6 * s);
                }

                using (var f1 = new Font("Segoe UI Semibold", 9f))
                using (var f2 = new Font("Segoe UI", 8f))
                {
                    TextRenderer.DrawText(g, it.Title, f1, new Point(54, y + 9),
                        text);
                    TextRenderer.DrawText(g, it.Date, f2, new Point(54, y + 29),
                        dark ? WalletTheme.Muted : Color.FromArgb(120, 130, 145));
                }

                Color c = it.IsIn ? (dark ? WalletTheme.Positive : Color.FromArgb(13, 122, 85)) : text;
                using (var f = new Font("Segoe UI Semibold", 10f))
                    TextRenderer.DrawText(g, it.Amount, f,
                        new Rectangle(0, y, Width - 8, RowHeight), c,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }
    }
}

