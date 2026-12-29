using EMini_Wallet.Customcontrol;
using static EMini_Wallet.CollectionUI;

namespace EMini_Wallet;

partial class WalletControl
{
    private readonly Label walletName = Caption("lblWalletName", "", new(100, 17, 490, 32), 15, Navy, true);
    private readonly Label identifier = Caption("lblCurrency", "", new(100, 49, 490, 24), 10, Muted);
    private readonly Label balance = Caption("txtBalance", "", new(600, 35, 366, 46), 21, Color.Black, true, ContentAlignment.MiddleRight);
    private readonly Label unit = Caption("CurrencyBadge", "", new(0, 0, 58, 54), 11, Color.White, true, ContentAlignment.MiddleCenter);
    private readonly RoundedPanel badge = new() { Bounds = new(26, 20, 58, 54), BackColor = Navy, CornerRadius = 14 };

    private void InitializeComponent()
    {
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(7, 15);
        Size = new Size(992, 152);
        Margin = Padding.Empty;
        BackColor = Color.Transparent;
        var row = new RoundedPanel { Name = "MainWallet_Panel", BackColor = Color.White, Dock = DockStyle.Fill };
        badge.Controls.Add(unit);
        var deposit = Button("depositbtn", "Deposit", new(26, 94, 135, 38), true);
        var transfer = Button("uiButton2", "Transfer", new(173, 94, 135, 38));
        var withdraw = Button("uiButton1", "Withdraw", new(320, 94, 135, 38));
        deposit.Click += (_, _) => open(new Deposit());
        transfer.Click += (_, _) => open(new Send());
        withdraw.Click += (_, _) => open(new Withdraw());
        row.Controls.AddRange([badge, walletName, identifier, balance, deposit, transfer, withdraw,
            Caption("BalanceLabel", "Available balance", new(680, 14, 286, 24), 10, Muted, false, ContentAlignment.MiddleRight)]);
        RemovalDialog.AddButton(row, "DeleteWallet", "Delete wallet", new(831, 94, 135, 38), () => delete());
        Controls.Add(row);
    }
}
