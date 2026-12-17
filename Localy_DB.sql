-- Localy SaaS - Initial Database Script (SQL Server)

IF DB_ID(N'LocalyDb') IS NULL CREATE DATABASE LocalyDb;
GO
USE LocalyDb;
GO

-- 1. Platform tables (global)
CREATE TABLE dbo.Plans (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(30) NOT NULL UNIQUE,
    Name NVARCHAR(100) NOT NULL,
    MonthlyPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
    MaxProducts INT NULL,
    MaxStaff INT NULL,
    MaxOrdersPerMonth INT NULL,
    AllowCustomDomain BIT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Users (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    Email NVARCHAR(256) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(30) NULL,
    EmailConfirmed BIT NOT NULL DEFAULT 0,
    IsPlatformAdmin BIT NOT NULL DEFAULT 0,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Status CHECK (Status IN ('Active','Suspended','Deleted'))
);

CREATE TABLE dbo.Roles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL
);

CREATE TABLE dbo.Permissions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PermissionKey NVARCHAR(80) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL
);

CREATE TABLE dbo.RolePermissions (
    RoleId INT NOT NULL REFERENCES dbo.Roles(Id),
    PermissionId INT NOT NULL REFERENCES dbo.Permissions(Id),
    PRIMARY KEY (RoleId, PermissionId)
);

CREATE TABLE dbo.ReservedSlugs (
    Slug NVARCHAR(63) NOT NULL PRIMARY KEY
);

-- 2. Tenancy
CREATE TABLE dbo.Tenants (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Slug NVARCHAR(63) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Draft',
    IsPublished BIT NOT NULL DEFAULT 0,
    PlanId INT NULL REFERENCES dbo.Plans(Id),
    SuspensionReason NVARCHAR(500) NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc DATETIME2 NULL,
    CONSTRAINT UQ_Tenants_Slug UNIQUE (Slug),
    CONSTRAINT CK_Tenants_Status CHECK (Status IN ('Draft','Active','Suspended','Deleted')),
    CONSTRAINT CK_Tenants_Slug CHECK (Slug NOT LIKE '%[^a-z0-9-]%' AND LEN(Slug) >= 3)
);

CREATE TABLE dbo.TenantMemberships (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    UserId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Users(Id),
    RoleId INT NOT NULL REFERENCES dbo.Roles(Id),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Membership UNIQUE (TenantId, UserId),
    CONSTRAINT CK_Membership_Status CHECK (Status IN ('Invited','Active','Removed'))
);

CREATE TABLE dbo.StoreSettings (
    TenantId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY REFERENCES dbo.Tenants(Id),
    Description NVARCHAR(1000) NULL,
    LogoObjectKey NVARCHAR(300) NULL,
    ContactEmail NVARCHAR(256) NULL,
    ContactPhone NVARCHAR(30) NULL,
    Currency CHAR(3) NOT NULL DEFAULT 'EGP',
    DefaultLocale NVARCHAR(10) NOT NULL DEFAULT 'ar-EG',
    ThemeJson NVARCHAR(MAX) NULL,
    ShippingFlatFee DECIMAL(18,2) NOT NULL DEFAULT 0,
    AllowGuestCheckout BIT NOT NULL DEFAULT 1,
    UpdatedAtUtc DATETIME2 NULL,
    CONSTRAINT CK_StoreSettings_Theme CHECK (ThemeJson IS NULL OR ISJSON(ThemeJson) = 1),
    CONSTRAINT CK_StoreSettings_Fee CHECK (ShippingFlatFee >= 0)
);

CREATE TABLE dbo.TenantSubscriptions (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    PlanId INT NOT NULL REFERENCES dbo.Plans(Id),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    PeriodStart DATETIME2 NOT NULL,
    PeriodEnd DATETIME2 NULL,
    CONSTRAINT CK_Sub_Status CHECK (Status IN ('Trial','Active','PastDue','Cancelled','Expired'))
);

-- 3. Catalogue and inventory
CREATE TABLE dbo.Categories (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    Name NVARCHAR(100) NOT NULL,
    Slug NVARCHAR(100) NOT NULL,
    SortOrder INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Categories_TenantId_Id UNIQUE (TenantId, Id),
    CONSTRAINT UQ_Categories_Slug UNIQUE (TenantId, Slug)
);

CREATE TABLE dbo.Products (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    CategoryId UNIQUEIDENTIFIER NULL,
    SKU NVARCHAR(60) NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Slug NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Price DECIMAL(18,2) NOT NULL,
    Currency CHAR(3) NOT NULL DEFAULT 'EGP',
    StockQty INT NOT NULL DEFAULT 0,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Draft',
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc DATETIME2 NULL,
    RowVersion ROWVERSION,
    CONSTRAINT UQ_Products_TenantId_Id UNIQUE (TenantId, Id),
    CONSTRAINT UQ_Products_SKU UNIQUE (TenantId, SKU),
    CONSTRAINT UQ_Products_Slug UNIQUE (TenantId, Slug),
    CONSTRAINT FK_Products_Category FOREIGN KEY (TenantId, CategoryId) REFERENCES dbo.Categories (TenantId, Id),
    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    CONSTRAINT CK_Products_Stock CHECK (StockQty >= 0),
    CONSTRAINT CK_Products_Status CHECK (Status IN ('Draft','Published','Archived'))
);

CREATE TABLE dbo.ProductImages (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    ProductId UNIQUEIDENTIFIER NOT NULL,
    ObjectKey NVARCHAR(300) NOT NULL,
    AltText NVARCHAR(200) NULL,
    SortOrder INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_ProductImages_Product FOREIGN KEY (TenantId, ProductId) REFERENCES dbo.Products (TenantId, Id)
);

-- 4. Customers, discounts, orders
CREATE TABLE dbo.Customers (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    UserId UNIQUEIDENTIFIER NULL REFERENCES dbo.Users(Id),
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(256) NULL,
    Phone NVARCHAR(30) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Customers_TenantId_Id UNIQUE (TenantId, Id),
    CONSTRAINT UQ_Customers_Phone UNIQUE (TenantId, Phone)
);

CREATE TABLE dbo.Addresses (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Label NVARCHAR(50) NULL,
    IsDefault BIT NOT NULL DEFAULT 0,
    City NVARCHAR(100) NOT NULL,
    Area NVARCHAR(100) NULL,
    AddressLine NVARCHAR(300) NOT NULL,
    CONSTRAINT FK_Addresses_Customer FOREIGN KEY (TenantId, CustomerId) REFERENCES dbo.Customers (TenantId, Id)
);

CREATE TABLE dbo.Discounts (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    Code NVARCHAR(40) NOT NULL,
    Type NVARCHAR(20) NOT NULL,
    Value DECIMAL(18,2) NOT NULL,
    MinSubtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    StartsAtUtc DATETIME2 NULL,
    EndsAtUtc DATETIME2 NULL,
    UsageLimit INT NULL,
    UsedCount INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Discounts_TenantId_Id UNIQUE (TenantId, Id),
    CONSTRAINT UQ_Discounts_Code UNIQUE (TenantId, Code),
    CONSTRAINT CK_Discounts_Type CHECK (Type IN ('Percentage','FixedAmount')),
    CONSTRAINT CK_Discounts_Value CHECK (Value > 0 AND (Type <> 'Percentage' OR Value <= 100)),
    CONSTRAINT CK_Discounts_Dates CHECK (EndsAtUtc IS NULL OR StartsAtUtc IS NULL OR EndsAtUtc > StartsAtUtc),
    CONSTRAINT CK_Discounts_Usage CHECK (UsedCount >= 0 AND (UsageLimit IS NULL OR UsedCount <= UsageLimit))
);

CREATE TABLE dbo.TenantOrderCounters (
    TenantId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY REFERENCES dbo.Tenants(Id),
    LastOrderNumber INT NOT NULL DEFAULT 0
);

CREATE TABLE dbo.Orders (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    OrderNumber INT NOT NULL,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    PaymentMethod NVARCHAR(30) NOT NULL DEFAULT 'CashOnDelivery',
    PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Unpaid',
    DiscountId UNIQUEIDENTIFIER NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    DiscountTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    ShippingTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    GrandTotal DECIMAL(18,2) NOT NULL,
    CustomerNameSnapshot NVARCHAR(150) NOT NULL,
    CustomerPhoneSnapshot NVARCHAR(30) NOT NULL,
    CustomerEmailSnapshot NVARCHAR(256) NULL,
    ShipCity NVARCHAR(100) NOT NULL,
    ShipArea NVARCHAR(100) NULL,
    ShipAddressLine NVARCHAR(300) NOT NULL,
    Notes NVARCHAR(500) NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc DATETIME2 NULL,
    RowVersion ROWVERSION,
    CONSTRAINT UQ_Orders_TenantId_Id UNIQUE (TenantId, Id),
    CONSTRAINT UQ_Orders_Number UNIQUE (TenantId, OrderNumber),
    CONSTRAINT FK_Orders_Customer FOREIGN KEY (TenantId, CustomerId) REFERENCES dbo.Customers (TenantId, Id),
    CONSTRAINT FK_Orders_Discount FOREIGN KEY (TenantId, DiscountId) REFERENCES dbo.Discounts (TenantId, Id),
    CONSTRAINT CK_Orders_Status CHECK (Status IN
        ('Pending','Confirmed','Processing','Shipped','Delivered','Cancelled','Rejected','Returned')),
    CONSTRAINT CK_Orders_PayMethod CHECK (PaymentMethod IN ('CashOnDelivery')),
    CONSTRAINT CK_Orders_PayStatus CHECK (PaymentStatus IN ('Unpaid','Pending','Paid','Failed','Refunded')),
    CONSTRAINT CK_Orders_Amounts CHECK (Subtotal >= 0 AND DiscountTotal >= 0 AND ShippingTotal >= 0
        AND DiscountTotal <= Subtotal AND GrandTotal = Subtotal - DiscountTotal + ShippingTotal)
);

CREATE TABLE dbo.OrderItems (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    ProductId UNIQUEIDENTIFIER NULL,
    ProductNameSnapshot NVARCHAR(200) NOT NULL,
    SKUSnapshot NVARCHAR(60) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    Quantity INT NOT NULL,
    LineTotal DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_OrderItems_Order FOREIGN KEY (TenantId, OrderId) REFERENCES dbo.Orders (TenantId, Id),
    CONSTRAINT FK_OrderItems_Product FOREIGN KEY (TenantId, ProductId) REFERENCES dbo.Products (TenantId, Id),
    CONSTRAINT CK_OrderItems_Qty CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_Price CHECK (UnitPrice >= 0 AND LineTotal = UnitPrice * Quantity)
);

CREATE TABLE dbo.OrderStatusHistory (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    FromStatus NVARCHAR(20) NULL,
    ToStatus NVARCHAR(20) NOT NULL,
    ChangedByUserId UNIQUEIDENTIFIER NULL REFERENCES dbo.Users(Id),
    ChangedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Note NVARCHAR(300) NULL,
    CONSTRAINT FK_OSH_Order FOREIGN KEY (TenantId, OrderId) REFERENCES dbo.Orders (TenantId, Id)
);

CREATE TABLE dbo.DiscountRedemptions (
    Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    DiscountId UNIQUEIDENTIFIER NOT NULL,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    RedeemedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Redemption_Order UNIQUE (TenantId, OrderId),
    CONSTRAINT FK_Red_Discount FOREIGN KEY (TenantId, DiscountId) REFERENCES dbo.Discounts (TenantId, Id),
    CONSTRAINT FK_Red_Order FOREIGN KEY (TenantId, OrderId) REFERENCES dbo.Orders (TenantId, Id),
    CONSTRAINT FK_Red_Customer FOREIGN KEY (TenantId, CustomerId) REFERENCES dbo.Customers (TenantId, Id)
);

CREATE TABLE dbo.IdempotencyKeys (
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    [Key] NVARCHAR(100) NOT NULL,
    OrderId UNIQUEIDENTIFIER NULL,
    RequestHash CHAR(64) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    PRIMARY KEY (TenantId, [Key])
);

-- 5. Audit and notifications
CREATE TABLE dbo.AuditLogs (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NULL,
    ActorUserId UNIQUEIDENTIFIER NULL,
    Action NVARCHAR(100) NOT NULL,
    EntityType NVARCHAR(100) NOT NULL,
    EntityId NVARCHAR(100) NULL,
    Outcome NVARCHAR(20) NOT NULL DEFAULT 'Success',
    CorrelationId NVARCHAR(100) NULL,
    TimestampUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Metadata NVARCHAR(MAX) NULL,
    CONSTRAINT CK_Audit_Metadata CHECK (Metadata IS NULL OR ISJSON(Metadata) = 1)
);

CREATE TABLE dbo.NotificationLogs (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Tenants(Id),
    Channel NVARCHAR(20) NOT NULL,
    Template NVARCHAR(80) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    AttemptCount INT NOT NULL DEFAULT 0,
    LastError NVARCHAR(500) NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_Notif_Channel CHECK (Channel IN ('Email','Sms')),
    CONSTRAINT CK_Notif_Status CHECK (Status IN ('Pending','Sent','Failed'))
);

-- 6. Indexes
CREATE INDEX IX_Products_Catalogue ON dbo.Products (TenantId, Status, CategoryId);
CREATE INDEX IX_Orders_History ON dbo.Orders (TenantId, CreatedAtUtc DESC);
CREATE INDEX IX_Orders_Queue ON dbo.Orders (TenantId, Status, CreatedAtUtc DESC);
CREATE INDEX IX_OrderItems_Order ON dbo.OrderItems (TenantId, OrderId);
CREATE INDEX IX_ProductImages_Product ON dbo.ProductImages (TenantId, ProductId, SortOrder);
CREATE INDEX IX_Memberships_User ON dbo.TenantMemberships (UserId, Status);
CREATE INDEX IX_Customers_Search ON dbo.Customers (TenantId, FullName);
CREATE UNIQUE INDEX UX_Customers_Account ON dbo.Customers (TenantId, UserId) WHERE UserId IS NOT NULL;
CREATE UNIQUE INDEX UX_Addresses_OneDefault ON dbo.Addresses (TenantId, CustomerId) WHERE IsDefault = 1;
CREATE INDEX IX_Audit_Tenant_Time ON dbo.AuditLogs (TenantId, TimestampUtc DESC);
CREATE INDEX IX_OSH_Order ON dbo.OrderStatusHistory (TenantId, OrderId, ChangedAtUtc);
GO

-- 7. Seed data
INSERT INTO dbo.Plans (Code, Name, MonthlyPrice, MaxProducts, MaxStaff, MaxOrdersPerMonth, AllowCustomDomain) VALUES
 ('free',    N'Free / Trial', 0, 20,   1,    50,   0),
 ('starter', N'Starter',      0, 200,  2,    500,  0),
 ('growth',  N'Growth',       0, 1000, 5,    NULL, 0),
 ('pro',     N'Pro',          0, NULL, NULL, NULL, 1);

INSERT INTO dbo.Roles (Name, Description) VALUES
 ('BrandOwner',       N'Full control of the tenant'),
 ('StoreManager',     N'Manage catalogue, orders, customers'),
 ('CatalogueManager', N'Manage products and categories'),
 ('OrderManager',     N'Process orders and view customers');

INSERT INTO dbo.Permissions (PermissionKey, Description) VALUES
 ('products.read',    N'View products'),
 ('products.write',   N'Create/update/archive products'),
 ('categories.write', N'Manage categories'),
 ('orders.read',      N'View orders'),
 ('orders.update',    N'Change order status'),
 ('customers.read',   N'View customers'),
 ('discounts.write',  N'Manage discounts'),
 ('dashboard.read',   N'View dashboard'),
 ('settings.write',   N'Edit store settings'),
 ('team.manage',      N'Invite/remove staff');

INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.Id, p.Id FROM dbo.Roles r CROSS JOIN dbo.Permissions p WHERE r.Name = 'BrandOwner';

INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.Id, p.Id FROM dbo.Roles r JOIN dbo.Permissions p ON p.PermissionKey IN
 ('products.read','products.write','categories.write','orders.read','orders.update','customers.read','dashboard.read')
WHERE r.Name = 'StoreManager';

INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.Id, p.Id FROM dbo.Roles r JOIN dbo.Permissions p ON p.PermissionKey IN
 ('products.read','products.write','categories.write')
WHERE r.Name = 'CatalogueManager';

INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.Id, p.Id FROM dbo.Roles r JOIN dbo.Permissions p ON p.PermissionKey IN
 ('orders.read','orders.update','customers.read')
WHERE r.Name = 'OrderManager';

INSERT INTO dbo.ReservedSlugs (Slug) VALUES
 ('admin'),('api'),('www'),('app'),('dashboard'),('login'),('register'),
 ('support'),('help'),('static'),('assets'),('localy'),('store'),('checkout');
GO
