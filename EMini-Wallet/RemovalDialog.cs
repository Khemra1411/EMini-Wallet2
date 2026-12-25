using Sunny.UI;

namespace EMini_Wallet;

internal sealed class RemovalDialog : AccountDialog
{
    private RemovalDialog(string action, string name, string identifier, string message, Action remove)
        : base(action + "?", "This action is permanent. Your transaction history will be kept.")
    {
        var description = Caption(message, 197, 10, Color.DimGray);
        description.Height = 65;
        var error = Caption("", 268, 10, Color.Firebrick);
        error.Height = 64;
        Controls.AddRange([Caption(name, 116, 14, Navy), Caption(identifier, 156, 11, Navy),
            description, error]);
        SaveButton.Name = "ConfirmRemoval";
        SaveButton.Text = action;
        SaveButton.FillColor = Color.Firebrick;
        SaveButton.Click += (_, _) => WalletUI.Try(this, () =>
        {
            try { remove(); }
            catch (ArgumentException ex) { error.Text = ex.Message; return; }
            DialogResult = DialogResult.OK;
        });
    }

    internal static RemovalDialog ForCard(WalletStore store, Card card) =>
        new("Close card", card.Label, $"{card.Type} card ending in {card.Digits}",
            "This card will stop working. Your wallet and its balance will stay available. To pause the card temporarily, use Freeze card.",
            () => store.CloseCard(card.Id));

    internal static RemovalDialog ForWallet(WalletStore store, Wallet wallet) =>
        new("Delete wallet", wallet.Name, $"{wallet.Number}  ·  " +
            (store.Preferences.Current.HideBalances ? WalletUI.HiddenBalance : wallet.Balance.ToString("N2")) +
            $" {wallet.Currency}",
            "This number will stop accepting transfers. Empty the wallet, close its cards and wait for pending transactions to finish.",
            () => store.DeleteWallet(wallet.Id));

    internal static void AddButton(Control parent, string name, string text, Rectangle bounds, Action open)
    {
        var button = new UIButton
        {
            Name = name, Text = text, Bounds = bounds, Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 10), Radius = 15,
            ForeColor = Color.Firebrick, FillColor = Color.White, RectColor = Color.RosyBrown,
            ForeHoverColor = Color.White, ForePressColor = Color.White,
            FillHoverColor = Color.Firebrick, FillPressColor = Color.DarkRed,
            RectHoverColor = Color.Firebrick, RectPressColor = Color.DarkRed
        };
        button.Click += (_, _) => open();
        parent.Controls.Add(button);
        button.BringToFront();
    }
}
