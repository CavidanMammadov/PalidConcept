/*
   Admin API-nin yaratdığı ortaq bazaya müştəri API-sinin cədvəllərini əlavə edir.
   Admin API hər işə düşəndə migration-lardan sonra bunu avtomatik icra edir.
   İdempotentdir: mövcud cədvələ toxunmur, heç nə silmir.
*/

IF OBJECT_ID(N'dbo.Users') IS NULL
BEGIN
    CREATE TABLE [Users] (
        [Id] uniqueidentifier NOT NULL,
        [UserName] nvarchar(100) NULL,
        [FullName] nvarchar(200) NULL,
        [Email] nvarchar(320) NULL,
        [PhoneNumber] nvarchar(32) NULL,
        [RefreshToken] nvarchar(max) NULL,
        [RefreshTokenExpiredAt] datetime2 NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [LastModifiedAt] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [DeletedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
    CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]) WHERE [Email] IS NOT NULL;
    CREATE UNIQUE INDEX [IX_Users_PhoneNumber] ON [Users] ([PhoneNumber]) WHERE [PhoneNumber] IS NOT NULL;
END;
GO

IF OBJECT_ID(N'dbo.EmailOtps') IS NULL
BEGIN
    CREATE TABLE [EmailOtps] (
        [Id] uniqueidentifier NOT NULL,
        [Email] nvarchar(150) NULL,
        [PhoneNumber] nvarchar(32) NULL,
        [Code] nvarchar(256) NOT NULL,
        [ExpireAt] datetime2 NOT NULL,
        [IsUsed] bit NOT NULL,
        [AttemptCount] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_EmailOtps] PRIMARY KEY ([Id])
    );
    CREATE INDEX [IX_EmailOtps_Email_CreatedAt] ON [EmailOtps] ([Email], [CreatedAt]) WHERE [Email] IS NOT NULL;
    CREATE INDEX [IX_EmailOtps_PhoneNumber_CreatedAt] ON [EmailOtps] ([PhoneNumber], [CreatedAt]) WHERE [PhoneNumber] IS NOT NULL;
END;
GO

IF OBJECT_ID(N'dbo.Wishlists') IS NULL
BEGIN
    CREATE TABLE [Wishlists] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Wishlists] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Wishlists_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Wishlists_UserId] ON [Wishlists] ([UserId]);
END;
GO

IF OBJECT_ID(N'dbo.ProductWishlist') IS NULL
BEGIN
    CREATE TABLE [ProductWishlist] (
        [ProductsId] uniqueidentifier NOT NULL,
        [WishlistsId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ProductWishlist] PRIMARY KEY ([ProductsId], [WishlistsId]),
        CONSTRAINT [FK_ProductWishlist_Products_ProductsId] FOREIGN KEY ([ProductsId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ProductWishlist_Wishlists_WishlistsId] FOREIGN KEY ([WishlistsId]) REFERENCES [Wishlists] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_ProductWishlist_WishlistsId] ON [ProductWishlist] ([WishlistsId]);
END;
GO

IF OBJECT_ID(N'dbo.Baskets') IS NULL
BEGIN
    CREATE TABLE [Baskets] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NULL,
        [GuestId] nvarchar(100) NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [LastModifiedAt] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [DeletedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_Baskets] PRIMARY KEY ([Id])
    );
END;
GO

IF OBJECT_ID(N'dbo.BasketItems') IS NULL
BEGIN
    CREATE TABLE [BasketItems] (
        [Id] uniqueidentifier NOT NULL,
        [BasketId] uniqueidentifier NOT NULL,
        [ProductId] uniqueidentifier NOT NULL,
        [Quantity] int NOT NULL,
        [AdditionalNotes] nvarchar(500) NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [LastModifiedAt] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [DeletedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_BasketItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BasketItems_Baskets_BasketId] FOREIGN KEY ([BasketId]) REFERENCES [Baskets] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_BasketItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_BasketItems_BasketId] ON [BasketItems] ([BasketId]);
    CREATE INDEX [IX_BasketItems_ProductId] ON [BasketItems] ([ProductId]);
END;
GO

-- Köhnə sxemdən qalan məcburi sütunlar yeni səbət sətrini bloklamasın
IF OBJECT_ID(N'dbo.BasketItems') IS NOT NULL
BEGIN
    DECLARE @sql nvarchar(max) = N'';
    SELECT @sql += N'ALTER TABLE dbo.BasketItems ALTER COLUMN ' + QUOTENAME(c.name) + N' ' + t.name +
        CASE WHEN t.name = N'nvarchar' THEN N'(' + CASE c.max_length WHEN -1 THEN N'max' ELSE CAST(c.max_length / 2 AS nvarchar(10)) END + N')' ELSE N'' END + N' NULL;'
    FROM sys.columns c
    JOIN sys.types t ON t.user_type_id = c.user_type_id
    WHERE c.object_id = OBJECT_ID(N'dbo.BasketItems') AND c.is_nullable = 0
      AND c.name IN (N'SelectedSize', N'HasBalloons', N'Gift');
    EXEC sp_executesql @sql;
END;
GO
