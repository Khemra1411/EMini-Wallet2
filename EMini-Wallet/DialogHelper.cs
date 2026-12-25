using System;
using System.Collections.Generic;
using System.Text;

namespace EMini_Wallet
{
    public static class DialogHelper
    {
        public static DialogResult ShowWithDim(Form owner, Form dialog, double opacity = 0.5,
            Control? highlight = null)
        {
            using var overlay = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                Bounds = owner.Bounds,
                BackColor = Color.Black,
                Opacity = opacity,
                ShowInTaskbar = false
            };

            if (highlight != null)
            {
                // Keep the selected sidebar item gold while the rest of the page is dimmed.
                var bounds = highlight.RectangleToScreen(highlight.ClientRectangle);
                bounds.Offset(-overlay.Left, -overlay.Top);
                var dimmed = new Region(overlay.ClientRectangle);
                dimmed.Exclude(bounds);
                overlay.Region = dimmed;
            }
            overlay.Show(owner);

            dialog.StartPosition = FormStartPosition.CenterParent;
            var result = dialog.ShowDialog(overlay);

            overlay.Close();
            return result;
        }
    }

}
