USE LocalyDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE Slug = 'cairo-leather')
    INSERT INTO dbo.Tenants (Id, Name, Slug, Status, IsPublished, ReviewStatus) VALUES (NEWID(), N'Cairo Leather Co.', 'cairo-leather', 'Active', 1, 'Approved');
IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE Slug = 'nile-ceramics')
    INSERT INTO dbo.Tenants (Id, Name, Slug, Status, IsPublished, ReviewStatus) VALUES (NEWID(), N'Nile Ceramics', 'nile-ceramics', 'Active', 1, 'Approved');
IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE Slug = 'alex-soap-house')
    INSERT INTO dbo.Tenants (Id, Name, Slug, Status, IsPublished, ReviewStatus) VALUES (NEWID(), N'Alex Soap House', 'alex-soap-house', 'Draft', 0, 'Draft');
GO

---------------- cairo-leather ----------------
DECLARE @cairo UNIQUEIDENTIFIER = (SELECT Id FROM dbo.Tenants WHERE Slug = 'cairo-leather');

IF @cairo IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.StoreSettings WHERE TenantId = @cairo)
    INSERT INTO dbo.StoreSettings (TenantId, Description, ThemeJson, ShippingFlatFee, AllowGuestCheckout)
    VALUES (@cairo, N'Hand-stitched leather bags, wallets and belts made in small batches in Cairo.', N'{"accent":"#226b52"}', 60, 1);

IF @cairo IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE TenantId = @cairo)
BEGIN
    DECLARE @cBags UNIQUEIDENTIFIER = NEWID(), @cWallets UNIQUEIDENTIFIER = NEWID(), @cBelts UNIQUEIDENTIFIER = NEWID(),
            @cAcc UNIQUEIDENTIFIER = NEWID(), @cTravel UNIQUEIDENTIFIER = NEWID();

    INSERT INTO dbo.Categories (Id, TenantId, Name, Slug, SortOrder, IsActive, CreatedAtUtc) VALUES
        (@cBags,    @cairo, N'Bags',        'bags',        1, 1, SYSUTCDATETIME()),
        (@cWallets, @cairo, N'Wallets',     'wallets',     2, 1, SYSUTCDATETIME()),
        (@cBelts,   @cairo, N'Belts',       'belts',       3, 1, SYSUTCDATETIME()),
        (@cAcc,     @cairo, N'Accessories', 'accessories', 4, 1, SYSUTCDATETIME()),
        (@cTravel,  @cairo, N'Travel',      'travel',      5, 1, SYSUTCDATETIME());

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
END

IF @cairo IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Discounts WHERE TenantId = @cairo)
    INSERT INTO dbo.Discounts (TenantId, Code, Type, Value, MinSubtotal, StartsAtUtc, EndsAtUtc, UsageLimit, UsedCount, IsActive, CreatedAtUtc) VALUES
        (@cairo, 'WELCOME10', 'Percentage',  10,  500,  '2026-11-01', '2027-12-31', 100, 14, 1, SYSUTCDATETIME()),
        (@cairo, 'EID100',    'FixedAmount', 100, 1000, '2027-01-01', '2027-01-10', 50,  0,  1, SYSUTCDATETIME()),
        (@cairo, 'NOV15',     'Percentage',  15,  800,  '2026-11-01', '2026-11-15', 50,  50, 1, SYSUTCDATETIME());
GO

---------------- nile-ceramics ----------------
DECLARE @nile UNIQUEIDENTIFIER = (SELECT Id FROM dbo.Tenants WHERE Slug = 'nile-ceramics');

IF @nile IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.StoreSettings WHERE TenantId = @nile)
    INSERT INTO dbo.StoreSettings (TenantId, Description, ThemeJson, ShippingFlatFee, AllowGuestCheckout)
    VALUES (@nile, N'Wheel-thrown ceramics for the table.', N'{"accent":"#b8512f"}', 45, 1);

IF @nile IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE TenantId = @nile)
BEGIN
    DECLARE @nMugs UNIQUEIDENTIFIER = NEWID(), @nBowls UNIQUEIDENTIFIER = NEWID(), @nPlates UNIQUEIDENTIFIER = NEWID();

    INSERT INTO dbo.Categories (Id, TenantId, Name, Slug, SortOrder, IsActive, CreatedAtUtc) VALUES
        (@nMugs,   @nile, N'Mugs',   'mugs',   1, 1, SYSUTCDATETIME()),
        (@nBowls,  @nile, N'Bowls',  'bowls',  2, 1, SYSUTCDATETIME()),
        (@nPlates, @nile, N'Plates', 'plates', 3, 1, SYSUTCDATETIME());

    INSERT INTO dbo.Products (TenantId, CategoryId, SKU, Name, Slug, Description, Price, StockQty, Status, CreatedAtUtc) VALUES
        (@nile, @nMugs,   'CER-001', N'Stoneware mug',    'stoneware-mug',    N'A hand-thrown mug that holds 300 ml.', 220, 40, 'Published', '2026-11-06'),
        (@nile, @nBowls,  'CER-002', N'Serving bowl',     'serving-bowl',     N'A wide bowl glazed in nile green.', 640, 9, 'Published', '2026-11-05'),
        (@nile, @nPlates, 'CER-003', N'Dinner plate set', 'dinner-plate-set', N'Set of four plates, dishwasher safe.', 1500, 4, 'Published', '2026-11-04');
END
GO

---------------- alex-soap-house (Draft) ----------------
DECLARE @alex UNIQUEIDENTIFIER = (SELECT Id FROM dbo.Tenants WHERE Slug = 'alex-soap-house');

IF @alex IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.StoreSettings WHERE TenantId = @alex)
    INSERT INTO dbo.StoreSettings (TenantId, Description, ThemeJson, AllowGuestCheckout)
    VALUES (@alex, N'Cold-process soaps from Alexandria.', N'{"accent":"#3b5a94"}', 1);

IF @alex IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE TenantId = @alex)
BEGIN
    DECLARE @aSoap UNIQUEIDENTIFIER = NEWID();
    INSERT INTO dbo.Categories (Id, TenantId, Name, Slug, SortOrder, IsActive, CreatedAtUtc)
    VALUES (@aSoap, @alex, N'Soap', 'soap', 1, 1, SYSUTCDATETIME());

    INSERT INTO dbo.Products (TenantId, CategoryId, SKU, Name, Slug, Description, Price, StockQty, Status, CreatedAtUtc)
    VALUES (@alex, @aSoap, 'SOP-001', N'Olive oil soap', 'olive-oil-soap', N'A gentle bar made with olive oil.', 90, 60, 'Published', SYSUTCDATETIME());
END
GO

SELECT 'Tenants' t, COUNT(*) c FROM dbo.Tenants
UNION ALL SELECT 'Categories', COUNT(*) FROM dbo.Categories
UNION ALL SELECT 'Products', COUNT(*) FROM dbo.Products
UNION ALL SELECT 'StoreSettings', COUNT(*) FROM dbo.StoreSettings
UNION ALL SELECT 'Discounts', COUNT(*) FROM dbo.Discounts;