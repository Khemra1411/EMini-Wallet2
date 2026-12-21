-- Run once against the existing Mini_Ewallet schema before starting the app.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.wallets','wallet_name') IS NULL
    ALTER TABLE dbo.wallets ADD wallet_name nvarchar(50) NOT NULL DEFAULT N'Main Wallet';
IF COL_LENGTH('dbo.wallets','currency') IS NULL
    ALTER TABLE dbo.wallets ADD currency char(3) NOT NULL DEFAULT 'USD' CHECK (currency IN ('USD','KHR'));
IF COL_LENGTH('dbo.payment_methods','wallet_id') IS NULL
    ALTER TABLE dbo.payment_methods ADD
        wallet_id int NULL REFERENCES dbo.wallets(wallet_id),
        card_label nvarchar(50) NULL,
        daily_limit decimal(18,2) NULL CHECK (daily_limit >= 0),
        online_enabled bit NOT NULL DEFAULT 0,
        international_enabled bit NOT NULL DEFAULT 0,
        expires_on date NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.users') AND name='UX_users_email')
    CREATE UNIQUE INDEX UX_users_email ON dbo.users(email);
COMMIT;
