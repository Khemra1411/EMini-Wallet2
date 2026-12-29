using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace EMini_Wallet;

internal sealed class ReceiptForm : Form
{
    private readonly Bitmap preview;
    private readonly ActivityRow transaction;

    internal static void Open(Form owner, ActivityRow row)
    {
        using var dialog = new ReceiptForm(row, WalletTheme.IsDark(owner));
        DialogHelper.ShowWithDim(owner, dialog);
    }

    internal ReceiptForm(ActivityRow row, bool dark)
    {
        transaction = row;
        Text = row.Posted ? "Transaction receipt" : "Transaction details";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        BackColor = dark ? WalletTheme.Surface : Color.White;
        preview = ReceiptImage.Render(row, dark);
        int height = Math.Min(500, preview.Height / 2);
        ClientSize = new Size(500, height + 78);
        var viewport = new Panel { Name = "ReceiptPreview", Dock = DockStyle.Fill, AutoScroll = true };
        var picture = new PictureBox
        {
            Image = preview, SizeMode = PictureBoxSizeMode.StretchImage, Dock = DockStyle.Top,
            Height = preview.Height / 2, AccessibleName = Text,
            AccessibleDescription = $"PayPocket {row.Type}, {row.Amount}, {row.Status}, {row.Date:g}, " +
                $"{row.Wallet}, {row.Reference}, {row.Note}"
        };
        viewport.Controls.Add(picture);
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 78 };
        var close = CollectionUI.Button("CloseReceipt", "Done", new(338, 16, 138, 44), true);
        var copy = CollectionUI.Button("CopyReference", "Copy ID", new(24, 16, 144, 44));
        var save = CollectionUI.Button("SaveReceipt", "Save PNG", new(181, 16, 144, 44));
        copy.AccessibleName = "Copy transaction reference";
        copy.Click += (_, _) =>
        {
            try
            {
                Clipboard.SetText(transaction.Reference);
                copy.Text = "ID copied";
            }
            catch (ExternalException)
            {
                MessageBox.Show(this, "The clipboard is busy. Try again.", "PayPocket");
            }
        };
        save.Click += (_, _) => SaveImage();
        close.Click += (_, _) => DialogResult = DialogResult.OK;
        footer.Controls.AddRange([copy, save, close]);
        Controls.AddRange([viewport, footer]);
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; };
    }

    private void SaveImage()
    {
        string kind = transaction.Posted ? "Receipt" : "Details";
        using var picker = new SaveFileDialog
        {
            Filter = "PNG image (*.png)|*.png", DefaultExt = "png",
            FileName = $"PayPocket-{kind}-{transaction.Date:yyyyMMdd-HHmmss}.png"
        };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            preview.Save(picker.FileName, ImageFormat.Png);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ExternalException)
        {
            MessageBox.Show(this, "Could not save the image. Try another folder.", "PayPocket");
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) preview?.Dispose();
        base.Dispose(disposing);
    }
}

// The preview and the saved PNG use exactly the same pixels, including the simulation label.
internal static class ReceiptImage
{
    internal static Bitmap Render(ActivityRow row, bool dark)
    {
        const int width = 500, scale = 2;
        using var brand = new Font("Segoe UI", 20, FontStyle.Bold, GraphicsUnit.Pixel);
        using var heading = new Font("Segoe UI Semibold", 17, GraphicsUnit.Pixel);
        using var body = new Font("Segoe UI", 15, GraphicsUnit.Pixel);
        using var small = new Font("Segoe UI Semibold", 13, GraphicsUnit.Pixel);
        using var reference = new Font("Consolas", 15, GraphicsUnit.Pixel);
        using var right = new StringFormat { Alignment = StringAlignment.Far };
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        using var ink = new SolidBrush(dark ? WalletTheme.Text : CollectionUI.Navy);
        using var muted = new SolidBrush(dark ? WalletTheme.Muted : CollectionUI.Muted);
        using var line = new Pen(dark ? WalletTheme.Line : CollectionUI.Border) { DashStyle = DashStyle.Dash };
        using var background = new SolidBrush(CollectionUI.Navy);
        using var state = new SolidBrush(row.Posted ? (dark ? WalletTheme.Positive : Color.FromArgb(9, 121, 83)) : ink.Color);
        string title = row.Posted ? "Transaction receipt" : "Transaction details";
        string action = row.Type switch
        {
            "Withdraw" => "Withdrawal",
            "Transfer" => row.Delta < 0 ? "Outgoing transfer" : "Incoming transfer",
            _ => row.Type
        };
        var fields = new List<(string Name, string Value)>
        {
            ("Wallet", row.Wallet),
            ("Local time", row.Date.ToString("dd MMM yyyy   HH:mm:ss")),
            ("Reference ID", row.Reference)
        };
        if (row.OtherWalletSuffix is { Length: > 0 } suffix)
            fields.Insert(1, (row.Delta < 0 ? "To wallet" : "From wallet", "•••• " + suffix));
        var note = string.Join(" ", row.Note.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (row.Type is "Deposit" or "Withdraw" && note.EndsWith(" ·")) note = note[..^2];
        if (note.Length > 0) fields.Add(("Note", note));

        // Measure wrapped values first so long wallet names and notes survive export.
        using var sample = new Bitmap(1, 1);
        using var measure = Graphics.FromImage(sample);
        using var normal = new Font("Segoe UI", 30, FontStyle.Bold, GraphicsUnit.Pixel);
        float factor = Math.Min(1, 460 / measure.MeasureString(row.Amount, normal).Width);
        using var amount = new Font(normal.FontFamily, normal.Size * factor, FontStyle.Bold, GraphicsUnit.Pixel);
        Font ValueFont(string name) => name == "Reference ID" ? reference : body;
        var heights = fields.Select(f => 17 + (int)Math.Ceiling(
            measure.MeasureString(f.Value, ValueFont(f.Name), 319, right).Height)).ToArray();
        int bottom = 207 + heights.Sum();
        var image = new Bitmap(width * scale, (bottom + 56) * scale);
        using var g = Graphics.FromImage(image);
        g.ScaleTransform(scale, scale);
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(dark ? WalletTheme.Surface : Color.White);
        g.FillRectangle(background, 0, 0, width, 68);
        g.FillRectangle(Brushes.Gold, 0, 65, width, 3);
        g.DrawString("PayPocket", brand, Brushes.Gold, 26, 18);
        g.DrawString(title, heading, Brushes.White, new RectangleF(166, 21, 306, 28), right);
        g.DrawString(action, heading, muted, new RectangleF(0, 84, width, 27), center);
        g.DrawString(row.Amount, amount, ink, new RectangleF(6, 111, width - 12, 43), center);
        g.DrawString(row.Status, heading, state, new RectangleF(0, 158, width, 29), center);
        g.DrawLine(line, 28, 197, 472, 197);
        int y = 207;
        for (int i = 0; i < fields.Count; i++)
        {
            var (name, value) = fields[i];
            g.DrawString(name, body, muted, 26, y + 8);
            g.DrawString(value, ValueFont(name), ink, new RectangleF(150, y + 8, 322, heights[i] - 8), right);
            y += heights[i];
        }
        g.DrawLine(line, 28, bottom + 7, 472, bottom + 7);
        g.DrawString("PAYPOCKET", small, muted,
            new RectangleF(0, bottom + 22, width, 26), center);
        return image;
    }
}
