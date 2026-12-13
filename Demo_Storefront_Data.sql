
USE LocalyDb;
GO

DECLARE @cairo UNIQUEIDENTIFIER;

---------------------------------------------------------------- 
IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE Slug = 'cairo-leather')
BEGIN
    SET @cairo = NEWID();
    INSERT INTO dbo.Tenants (Id, Name, Slug, Status, IsPublished) VALUES (@cairo, N'Cairo Leather Co.', 'cairo-leather', 'Active', 1);
    INSERT INTO dbo.StoreSettings (TenantId, Description, ThemeJson, ShippingFlatFee)
    VALUES (@cairo, N'Hand-stitched leather bags, wallets and belts made in small batches in Cairo.', N'{"accent":"#226b52"}', 60);

    DECLARE @cBags UNIQUEIDENTIFIER = NEWID(), @cWallets UNIQUEIDENTIFIER = NEWID(), @cBelts UNIQUEIDENTIFIER = NEWID(),
            @cAcc UNIQUEIDENTIFIER = NEWID(), @cTravel UNIQUEIDENTIFIER = NEWID();
    INSERT INTO dbo.Categories (Id, TenantId, Name, Slug, SortOrder) VALUES
        (@cBags, @cairo, N'Bags', 'bags', 1), (@cWallets, @cairo, N'Wallets', 'wallets', 2), (@cBelts, @cairo, N'Belts', 'belts', 3),
        (@cAcc, @cairo, N'Accessories', 'accessories', 4), (@cTravel, @cairo, N'Travel', 'travel', 5);

    INSERT INTO dbo.Products (TenantId, CategoryId, SKU, Name, Slug, Description, Price, StockQty, Status, CreatedAtUtc) VALUES
        (@cairo, @cBags,    'BAG-001', N'Leather weekender bag', 'leather-weekender-bag', N'A roomy hand-stitched bag in full-grain leather with a cotton lining, zip pocket and brass hardware.', 2450, 14, 'Published', '2026-11-09'),
        (@cairo, @cBags,    'BAG-002', N'Everyday crossbody',    'everyday-crossbody',    N'A compact crossbody with an adjustable strap and two inner pockets, sized for a phone, keys and a wallet.', 1380, 22, 'Published', '2026-11-08'),
        (@cairo, @cWallets, 'WAL-002', N'Slim card wallet',      'slim-card-wallet',      N'Holds six cards and folded notes. Vegetable-tanned leather that darkens with use.', 420, 3, 'Published', '2026-11-07'),
        (@cairo, @cWallets, 'WAL-001', N'Zip travel wallet',     'zip-travel-wallet',     N'A zip-around organiser for passport, cards and boarding passes.', 760, 12, 'Published', '2026-11-06'),
        (@cairo, @cBelts,   'BLT-001', N'Classic stitched belt', 'classic-stitched-belt', N'A 3.5 cm belt with hand-stitched edges and a solid brass buckle.', 540, 31, 'Published', '2026-11-05'),
        (@cairo, @cAcc,     'ACC-001', N'Leather key holder',    'leather-key-holder',    N'Six hooks on a folding leather case, so keys stop scratching everything else.', 190, 5, 'Published', '2026-11-04'),
        (@cairo, @cTravel,  'TRV-001', N'Passport cover',        'passport-cover',        N'A slim cover with two card slots. Back in stock soon.', 310, 0, 'Published', '2026-11-03'),
        (@cairo, @cBags,    'BAG-003', N'Laptop sleeve',         'laptop-sleeve',         N'Padded sleeve for 13 to 14 inch laptops.', 890, 12, 'Draft', '2026-11-10'),
        (@cairo, @cAcc,     'ACC-002', N'Canvas tote',           'canvas-tote',           N'Retired after the first batch.', 360, 8, 'Archived', '2026-11-02');

    
    INSERT INTO dbo.Discounts (TenantId, Code, Type, Value, MinSubtotal, StartsAtUtc, EndsAtUtc, UsageLimit, UsedCount, IsActive) VALUES
        (@cairo, 'WELCOME10', 'Percentage', 10, 500,  '2026-11-01', '2027-12-31', 100, 14, 1),
        (@cairo, 'EID100',    'FixedAmount', 100, 1000, '2027-01-01', '2027-01-10', 50, 0, 1),
        (@cairo, 'NOV15',     'Percentage', 15, 800,  '2026-11-01', '2026-11-15', 50, 50, 1);
END
GO

---------------------------------------------------------------- 
IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE Slug = 'nile-ceramics')
BEGIN
    DECLARE @nile UNIQUEIDENTIFIER = NEWID();
    INSERT INTO dbo.Tenants (Id, Name, Slug, Status, IsPublished) VALUES (@nile, N'Nile Ceramics', 'nile-ceramics', 'Active', 1);
    INSERT INTO dbo.StoreSettings (TenantId, Description, ThemeJson, ShippingFlatFee)
    VALUES (@nile, N'Wheel-thrown ceramics for the table.', N'{"accent":"#b8512f"}', 45);

    DECLARE @nMugs UNIQUEIDENTIFIER = NEWID(), @nBowls UNIQUEIDENTIFIER = NEWID(), @nPlates UNIQUEIDENTIFIER = NEWID();
    INSERT INTO dbo.Categories (Id, TenantId, Name, Slug, SortOrder) VALUES
        (@nMugs, @nile, N'Mugs', 'mugs', 1), (@nBowls, @nile, N'Bowls', 'bowls', 2), (@nPlates, @nile, N'Plates', 'plates', 3);
    INSERT INTO dbo.Products (TenantId, CategoryId, SKU, Name, Slug, Description, Price, StockQty, Status, CreatedAtUtc) VALUES
        (@nile, @nMugs,   'CER-001', N'Stoneware mug',     'stoneware-mug',     N'A hand-thrown mug that holds 300 ml.', 220, 40, 'Published', '2026-11-06'),
        (@nile, @nBowls,  'CER-002', N'Serving bowl',      'serving-bowl',      N'A wide bowl glazed in nile green.', 640, 9, 'Published', '2026-11-05'),
        (@nile, @nPlates, 'CER-003', N'Dinner plate set',  'dinner-plate-set',  N'Set of four plates, dishwasher safe.', 1500, 4, 'Published', '2026-11-04');
END
GO

---------------------------------------------------------------- 
IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE Slug = 'alex-soap-house')
BEGIN
    DECLARE @alex UNIQUEIDENTIFIER = NEWID();
    INSERT INTO dbo.Tenants (Id, Name, Slug, Status, IsPublished) VALUES (@alex, N'Alex Soap House', 'alex-soap-house', 'Draft', 0);
    INSERT INTO dbo.StoreSettings (TenantId, Description, ThemeJson)
    VALUES (@alex, N'Cold-process soaps from Alexandria.', N'{"accent":"#3b5a94"}');

    DECLARE @aSoap UNIQUEIDENTIFIER = NEWID();
    INSERT INTO dbo.Categories (Id, TenantId, Name, Slug, SortOrder) VALUES (@aSoap, @alex, N'Soap', 'soap', 1);
    INSERT INTO dbo.Products (TenantId, CategoryId, SKU, Name, Slug, Description, Price, StockQty, Status) VALUES
        (@alex, @aSoap, 'SOP-001', N'Olive oil soap', 'olive-oil-soap', N'A gentle bar made with olive oil.', 90, 60, 'Published');
END
GO
