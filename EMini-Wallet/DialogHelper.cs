using System;
using System.Collections.Generic;
using System.Text;

namespace EMini_Wallet
{
    public static class DialogHelper
    {
        public static DialogResult ShowWithDim(Form owner, Form dialog, double opacity = 0.5)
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

            overlay.Show(owner);

            if (WalletTheme.IsDark(owner)) WalletTheme.Apply(dialog, true);
            dialog.StartPosition = FormStartPosition.CenterParent;
            var result = dialog.ShowDialog(overlay);

            overlay.Close();
            return result;
        }
    }

}
