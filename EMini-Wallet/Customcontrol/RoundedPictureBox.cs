using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Text;

namespace EMini_Wallet.Customcontrol
{
   
        public class RoundedPictureBox : PictureBox
        {
            [Category("Custom Appearance")]
            [Description("Controls the corner radius.")]
            [DefaultValue(20)]
            public int CornerRadius { get; set; } = 16;

            public RoundedPictureBox()
            {
                this.SizeMode = PictureBoxSizeMode.Zoom;
                this.Resize += (s, e) => UpdateRegion();
            }

            private void UpdateRegion()
            {
                if (Width <= 0 || Height <= 0)
                    return;

                int radius = Math.Max(0,
                    Math.Min(CornerRadius,
                    Math.Min(Width, Height) / 2));

                using (GraphicsPath path = new GraphicsPath())
                {
                    if (radius == 0)
                    {
                        path.AddRectangle(ClientRectangle);
                    }
                    else
                    {
                        int diameter = radius * 2;

                        path.AddArc(0, 0, diameter, diameter, 180, 90);
                        path.AddArc(Width - diameter, 0,
                            diameter, diameter, 270, 90);

                        path.AddArc(Width - diameter,
                            Height - diameter,
                            diameter, diameter, 0, 90);

                        path.AddArc(0, Height - diameter,
                            diameter, diameter, 90, 90);

                        path.CloseFigure();
                    }

                    this.Region?.Dispose();
                    this.Region = new Region(path);
                }

                this.Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath path = new GraphicsPath())
                {
                    int radius = Math.Max(0,
                        Math.Min(CornerRadius,
                        Math.Min(Width, Height) / 2));

                    if (radius == 0)
                    {
                        path.AddRectangle(ClientRectangle);
                    }
                    else
                    {
                        int diameter = radius * 2;

                        path.AddArc(0, 0, diameter, diameter, 180, 90);
                        path.AddArc(Width - diameter, 0,
                            diameter, diameter, 270, 90);
                        path.AddArc(Width - diameter,
                            Height - diameter,
                            diameter, diameter, 0, 90);
                        path.AddArc(0, Height - diameter,
                            diameter, diameter, 90, 90);

                        path.CloseFigure();
                    }

                    e.Graphics.SetClip(path);
                    base.OnPaint(e);
                }
            }
       }
    
}
