
USE LocalyDb;
GO

IF OBJECT_ID(N'dbo.Carts') IS NULL
BEGIN
    CREATE TABLE dbo.Carts (
        Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
        TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
        CustomerId UNIQUEIDENTIFIER NULL,          
        GuestToken NVARCHAR(64) NULL,             
        DiscountCode NVARCHAR(40) NULL,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL,
        CONSTRAINT UQ_Carts_TenantId_Id UNIQUE (TenantId, Id),
        CONSTRAINT FK_Carts_Customer FOREIGN KEY (TenantId, CustomerId) REFERENCES dbo.Customers (TenantId, Id),
        CONSTRAINT CK_Carts_Owner CHECK (CustomerId IS NOT NULL OR GuestToken IS NOT NULL)
    );

    -- سلة واحدة لكل زبون في المتجر، وسلة واحدة لكل ضيف في المتجر
    CREATE UNIQUE INDEX UX_Carts_Customer ON dbo.Carts (TenantId, CustomerId) WHERE CustomerId IS NOT NULL;
    CREATE UNIQUE INDEX UX_Carts_Guest ON dbo.Carts (TenantId, GuestToken) WHERE GuestToken IS NOT NULL;
END
GO

IF OBJECT_ID(N'dbo.CartItems') IS NULL
BEGIN
    CREATE TABLE dbo.CartItems (
        Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
        TenantId UNIQUEIDENTIFIER NOT NULL,
        CartId UNIQUEIDENTIFIER NOT NULL,
        ProductId UNIQUEIDENTIFIER NOT NULL,
        Quantity INT NOT NULL,
        PriceWhenAdded DECIMAL(18,2) NOT NULL,
        AddedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_CartItems_Cart FOREIGN KEY (TenantId, CartId) REFERENCES dbo.Carts (TenantId, Id) ON DELETE CASCADE,
        CONSTRAINT FK_CartItems_Product FOREIGN KEY (TenantId, ProductId) REFERENCES dbo.Products (TenantId, Id),
        CONSTRAINT UQ_CartItems_CartProduct UNIQUE (CartId, ProductId),
        CONSTRAINT CK_CartItems_Qty CHECK (Quantity > 0),
        CONSTRAINT CK_CartItems_Price CHECK (PriceWhenAdded >= 0)
    );
END
GO
