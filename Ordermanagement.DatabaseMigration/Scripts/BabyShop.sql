CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "AgeRanges" (
        "Id" uuid NOT NULL,
        "Code" character varying(50) NOT NULL,
        "Label" character varying(100),
        "MinMonths" integer NOT NULL,
        "MaxMonths" integer NOT NULL,
        "SizeLabel" character varying(50),
        "SortOrder" integer NOT NULL,
        CONSTRAINT "PK_AgeRanges" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_AgeRanges_Months" CHECK ("MinMonths" >= 0 AND "MaxMonths" >= "MinMonths")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "Brands" (
        "Id" uuid NOT NULL,
        "Name" character varying(200) NOT NULL,
        "Slug" character varying(200) NOT NULL,
        "LogoUrl" character varying(2048),
        "IsActive" boolean NOT NULL,
        CONSTRAINT "PK_Brands" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "Categories" (
        "Id" uuid NOT NULL,
        "SortOrder" integer NOT NULL,
        "IsActive" boolean NOT NULL,
        "FileUrl" character varying(2048),
        CONSTRAINT "PK_Categories" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "CategoryTranslations" (
        "Id" uuid NOT NULL,
        "CategoryId" uuid NOT NULL,
        "Language" character varying(10) NOT NULL,
        "Name" character varying(200) NOT NULL,
        "Description" text,
        "MetaTitle" character varying(200),
        "MetaDescription" character varying(500),
        CONSTRAINT "PK_CategoryTranslations" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_CategoryTranslations_Categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "Categories" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "Products" (
        "Id" uuid NOT NULL,
        "CategoryId" uuid NOT NULL,
        "BrandId" uuid NOT NULL,
        "Status" character varying(50) NOT NULL,
        "VatRate" numeric(4,2) NOT NULL,
        "IsOrganic" boolean NOT NULL,
        "IsFeatured" boolean NOT NULL,
        "PublishedAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        CONSTRAINT "PK_Products" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Products_Brands_BrandId" FOREIGN KEY ("BrandId") REFERENCES "Brands" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Products_Categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "Categories" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "ProductTranslations" (
        "Id" uuid NOT NULL,
        "ProductId" uuid NOT NULL,
        "Language" character varying(10) NOT NULL,
        "Name" character varying(200) NOT NULL,
        "Description" text,
        "MetaTitle" character varying(200),
        "MetaDescription" character varying(500),
        CONSTRAINT "PK_ProductTranslations" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ProductTranslations_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "ProductVariants" (
        "Id" uuid NOT NULL,
        "ProductId" uuid NOT NULL,
        "Barcode" character varying(50) NOT NULL,
        "AgeRangeId" uuid,
        "Size" character varying(50),
        "Color" character varying(50),
        "Price" numeric(18,2) NOT NULL,
        "WeightGrams" integer,
        "IsActive" boolean NOT NULL,
        "SortOrder" integer NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        CONSTRAINT "PK_ProductVariants" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ProductVariants_Price" CHECK ("Price" >= 0),
        CONSTRAINT "FK_ProductVariants_AgeRanges_AgeRangeId" FOREIGN KEY ("AgeRangeId") REFERENCES "AgeRanges" ("Id") ON DELETE SET NULL,
        CONSTRAINT "FK_ProductVariants_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "ProductImages" (
        "Id" uuid NOT NULL,
        "ProductId" uuid NOT NULL,
        "ProductVariantId" uuid NOT NULL,
        "FileUrl" character varying(2048) NOT NULL,
        "IsPrimary" boolean NOT NULL,
        CONSTRAINT "PK_ProductImages" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ProductImages_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id"),
        CONSTRAINT "FK_ProductImages_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE TABLE "StockItems" (
        "Id" uuid NOT NULL,
        "ProductVariantId" uuid NOT NULL,
        "QuantityOnHand" integer NOT NULL,
        "QuantityReserved" integer NOT NULL,
        "ReorderLevel" integer NOT NULL,
        CONSTRAINT "PK_StockItems" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_StockItems_QuantityOnHand" CHECK ("QuantityOnHand" >= 0),
        CONSTRAINT "CK_StockItems_QuantityReserved" CHECK ("QuantityReserved" >= 0),
        CONSTRAINT "CK_StockItems_ReorderLevel" CHECK ("ReorderLevel" >= 0),
        CONSTRAINT "FK_StockItems_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_AgeRanges_Code" ON "AgeRanges" ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Brands_Slug" ON "Brands" ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_CategoryTranslations_CategoryId_Language" ON "CategoryTranslations" ("CategoryId", "Language");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE INDEX "IX_ProductImages_ProductId" ON "ProductImages" ("ProductId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE INDEX "IX_ProductImages_ProductVariantId" ON "ProductImages" ("ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE INDEX "IX_Products_BrandId" ON "Products" ("BrandId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE INDEX "IX_Products_CategoryId" ON "Products" ("CategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_ProductTranslations_ProductId_Language" ON "ProductTranslations" ("ProductId", "Language");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE INDEX "IX_ProductVariants_AgeRangeId" ON "ProductVariants" ("AgeRangeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_ProductVariants_Barcode" ON "ProductVariants" ("Barcode");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE INDEX "IX_ProductVariants_ProductId" ON "ProductVariants" ("ProductId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    CREATE INDEX "IX_StockItems_ProductVariantId" ON "StockItems" ("ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261016235419_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261016235419_InitialCreate', '9.0.21');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE SEQUENCE "OrderNumbers" START WITH 100000 INCREMENT BY 1 NO CYCLE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE SEQUENCE "PurchaseOrderNumbers" START WITH 1000 INCREMENT BY 1 NO CYCLE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE SEQUENCE "ReturnNumbers" START WITH 1000 INCREMENT BY 1 NO CYCLE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Coupons" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "Code" character varying(32) NOT NULL,
        "Description" character varying(500),
        "DiscountType" character varying(32) NOT NULL,
        "Value" numeric(18,2) NOT NULL,
        "MinOrderAmount" numeric(18,2),
        "MaxDiscountAmount" numeric(18,2),
        "CategoryId" uuid,
        "MaxRedemptions" integer,
        "MaxRedemptionsPerCustomer" integer,
        "RedemptionCount" integer NOT NULL,
        "FirstOrderOnly" boolean NOT NULL,
        "StartsAt" timestamp with time zone,
        "EndsAt" timestamp with time zone,
        "IsActive" boolean NOT NULL,
        CONSTRAINT "PK_Coupons" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_Coupons_Percentage" CHECK ("DiscountType" <> 'Percentage' OR "Value" <= 100),
        CONSTRAINT "CK_Coupons_Value" CHECK ("Value" >= 0),
        CONSTRAINT "FK_Coupons_Categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "Categories" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "PaymentWebhookEvents" (
        "Id" uuid NOT NULL,
        "Provider" character varying(32) NOT NULL,
        "EventId" character varying(128) NOT NULL,
        "EventType" character varying(128) NOT NULL,
        "Payload" text NOT NULL,
        "ReceivedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "ProcessedAt" timestamp with time zone,
        "Error" character varying(2000),
        CONSTRAINT "PK_PaymentWebhookEvents" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "ShippingMethods" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "Code" character varying(64) NOT NULL,
        "Carrier" character varying(32) NOT NULL,
        "Price" numeric(18,2) NOT NULL,
        "FreeShippingThreshold" numeric(18,2),
        "MinDeliveryDays" integer NOT NULL,
        "MaxDeliveryDays" integer NOT NULL,
        "IsActive" boolean NOT NULL,
        "SortOrder" integer NOT NULL,
        CONSTRAINT "PK_ShippingMethods" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ShippingMethods_Days" CHECK ("MinDeliveryDays" >= 0 AND "MaxDeliveryDays" >= "MinDeliveryDays")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Suppliers" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "Name" character varying(200) NOT NULL,
        "ContactName" character varying(150),
        "Email" character varying(320),
        "PhoneNumber" character varying(32),
        "Website" character varying(512),
        "VatNumber" character varying(32),
        "Street" character varying(200),
        "PostalCode" character varying(16),
        "City" character varying(100),
        "CountryCode" character varying(2) NOT NULL,
        "Currency" character varying(3) NOT NULL,
        "PaymentTermsDays" integer NOT NULL,
        "DefaultLeadTimeDays" integer,
        "Notes" character varying(2000),
        "IsActive" boolean NOT NULL,
        "IsDeleted" boolean NOT NULL,
        "DeletedAt" timestamp with time zone,
        CONSTRAINT "PK_Suppliers" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Users" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "Email" character varying(320) NOT NULL,
        "NormalizedEmail" character varying(320) NOT NULL,
        "EmailConfirmed" boolean NOT NULL,
        "PasswordHash" character varying(512),
        "FirstName" character varying(100) NOT NULL,
        "LastName" character varying(100) NOT NULL,
        "PhoneNumber" character varying(32),
        "PreferredLanguage" character varying(2) NOT NULL,
        "Role" character varying(32) NOT NULL,
        "Status" character varying(32) NOT NULL,
        "MarketingConsent" boolean NOT NULL,
        "MarketingConsentAt" timestamp with time zone,
        "LastLoginAt" timestamp with time zone,
        "PaymentProviderCustomerId" character varying(128),
        "IsDeleted" boolean NOT NULL,
        "DeletedAt" timestamp with time zone,
        CONSTRAINT "PK_Users" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "VoucherCampaigns" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "Name" character varying(150) NOT NULL,
        "Description" character varying(1000),
        "ClaimCode" character varying(32),
        "VoucherAmount" numeric(18,2) NOT NULL,
        "MaxVouchers" integer,
        "IssuedCount" integer NOT NULL,
        "MaxPerUser" integer NOT NULL,
        "RequiredDocumentType" character varying(32),
        "StartsAt" timestamp with time zone NOT NULL,
        "EndsAt" timestamp with time zone,
        "VoucherValidityDays" integer,
        "IsActive" boolean NOT NULL,
        CONSTRAINT "PK_VoucherCampaigns" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_VoucherCampaigns_Amount" CHECK ("VoucherAmount" > 0),
        CONSTRAINT "CK_VoucherCampaigns_Issued" CHECK ("MaxVouchers" IS NULL OR "IssuedCount" <= "MaxVouchers")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "ShippingMethodTranslations" (
        "Id" uuid NOT NULL,
        "ShippingMethodId" uuid NOT NULL,
        "Language" character varying(2) NOT NULL,
        "Name" character varying(150) NOT NULL,
        "Description" character varying(500),
        CONSTRAINT "PK_ShippingMethodTranslations" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ShippingMethodTranslations_ShippingMethods_ShippingMethodId" FOREIGN KEY ("ShippingMethodId") REFERENCES "ShippingMethods" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "PurchaseOrders" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "Number" bigint NOT NULL DEFAULT (nextval('"PurchaseOrderNumbers"')),
        "SupplierId" uuid NOT NULL,
        "Status" character varying(32) NOT NULL,
        "Currency" character varying(3) NOT NULL,
        "TotalCost" numeric(18,4) NOT NULL,
        "OrderedAt" timestamp with time zone,
        "ExpectedDate" date,
        "ReceivedAt" timestamp with time zone,
        "Notes" character varying(2000),
        "CreatedByUserId" uuid,
        CONSTRAINT "PK_PurchaseOrders" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_PurchaseOrders_Suppliers_SupplierId" FOREIGN KEY ("SupplierId") REFERENCES "Suppliers" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "SupplierProducts" (
        "Id" uuid NOT NULL,
        "SupplierId" uuid NOT NULL,
        "ProductVariantId" uuid NOT NULL,
        "SupplierSku" character varying(64),
        "CostPrice" numeric(18,4) NOT NULL,
        "Currency" character varying(3) NOT NULL,
        "MinOrderQuantity" integer NOT NULL,
        "LeadTimeDays" integer,
        "IsPreferred" boolean NOT NULL,
        CONSTRAINT "PK_SupplierProducts" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_SupplierProducts_CostPrice" CHECK ("CostPrice" >= 0),
        CONSTRAINT "FK_SupplierProducts_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_SupplierProducts_Suppliers_SupplierId" FOREIGN KEY ("SupplierId") REFERENCES "Suppliers" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Addresses" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "UserId" uuid NOT NULL,
        "Label" character varying(60),
        "FirstName" character varying(100) NOT NULL,
        "LastName" character varying(100) NOT NULL,
        "Company" character varying(150),
        "Street" character varying(200) NOT NULL,
        "HouseNumber" character varying(20),
        "AddressLine2" character varying(200),
        "PostalCode" character varying(16) NOT NULL,
        "City" character varying(100) NOT NULL,
        "Canton" character varying(2),
        "CountryCode" character varying(2) NOT NULL,
        "PhoneNumber" character varying(32),
        "IsDefaultShipping" boolean NOT NULL,
        "IsDefaultBilling" boolean NOT NULL,
        CONSTRAINT "PK_Addresses" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Addresses_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Carts" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "UserId" uuid,
        "AnonymousId" uuid,
        "CouponCode" character varying(32),
        "ExpiresAt" timestamp with time zone,
        CONSTRAINT "PK_Carts" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Carts_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "ChildProfiles" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "UserId" uuid NOT NULL,
        "Nickname" character varying(100),
        "DueDate" date,
        "BirthDate" date,
        CONSTRAINT "PK_ChildProfiles" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ChildProfiles_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "ExternalLogins" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "Provider" character varying(32) NOT NULL,
        "ProviderKey" character varying(256) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_ExternalLogins" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ExternalLogins_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "UserDocuments" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "UserId" uuid NOT NULL,
        "Type" character varying(32) NOT NULL,
        "FileName" character varying(255) NOT NULL,
        "ContentType" character varying(100) NOT NULL,
        "SizeBytes" bigint NOT NULL,
        "StorageKey" character varying(512) NOT NULL,
        "Status" character varying(32) NOT NULL,
        "ReviewedByUserId" uuid,
        "ReviewedAt" timestamp with time zone,
        "RejectionReason" character varying(500),
        "DeleteAfter" timestamp with time zone,
        CONSTRAINT "PK_UserDocuments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_UserDocuments_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "WishlistItems" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "ProductId" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_WishlistItems" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_WishlistItems_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_WishlistItems_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "PurchaseOrderLines" (
        "Id" uuid NOT NULL,
        "PurchaseOrderId" uuid NOT NULL,
        "ProductVariantId" uuid NOT NULL,
        "QuantityOrdered" integer NOT NULL,
        "QuantityReceived" integer NOT NULL,
        "UnitCost" numeric(18,4) NOT NULL,
        CONSTRAINT "PK_PurchaseOrderLines" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_PurchaseOrderLines_Quantity" CHECK ("QuantityOrdered" > 0 AND "QuantityReceived" >= 0),
        CONSTRAINT "FK_PurchaseOrderLines_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_PurchaseOrderLines_PurchaseOrders_PurchaseOrderId" FOREIGN KEY ("PurchaseOrderId") REFERENCES "PurchaseOrders" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "GiftLists" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "OwnerUserId" uuid NOT NULL,
        "Title" character varying(150) NOT NULL,
        "Message" character varying(1000),
        "ShareCode" character varying(16) NOT NULL,
        "EventDate" date,
        "Visibility" character varying(32) NOT NULL,
        "ShippingAddressId" uuid,
        "IsActive" boolean NOT NULL,
        CONSTRAINT "PK_GiftLists" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_GiftLists_Addresses_ShippingAddressId" FOREIGN KEY ("ShippingAddressId") REFERENCES "Addresses" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_GiftLists_Users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "GiftListItems" (
        "Id" uuid NOT NULL,
        "GiftListId" uuid NOT NULL,
        "ProductVariantId" uuid NOT NULL,
        "QuantityWanted" integer NOT NULL,
        "QuantityPurchased" integer NOT NULL,
        "Priority" integer NOT NULL,
        "Note" character varying(500),
        CONSTRAINT "PK_GiftListItems" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_GiftListItems_Quantity" CHECK ("QuantityWanted" > 0 AND "QuantityPurchased" >= 0),
        CONSTRAINT "FK_GiftListItems_GiftLists_GiftListId" FOREIGN KEY ("GiftListId") REFERENCES "GiftLists" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_GiftListItems_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Orders" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "OrderNumber" bigint NOT NULL DEFAULT (nextval('"OrderNumbers"')),
        "UserId" uuid,
        "Email" character varying(320) NOT NULL,
        "Language" character varying(2) NOT NULL,
        "Status" character varying(32) NOT NULL,
        "PaymentStatus" character varying(32) NOT NULL,
        "FulfillmentStatus" character varying(32) NOT NULL,
        "Currency" character varying(3) NOT NULL,
        "Subtotal" numeric(18,2) NOT NULL,
        "DiscountTotal" numeric(18,2) NOT NULL,
        "ShippingTotal" numeric(18,2) NOT NULL,
        "TaxTotal" numeric(18,2) NOT NULL,
        "GrandTotal" numeric(18,2) NOT NULL,
        "VoucherTotal" numeric(18,2) NOT NULL,
        "AmountDue" numeric(18,2) NOT NULL,
        "ShippingMethodId" uuid,
        "ShippingMethodName" character varying(150),
        "ShippingAddress_FirstName" character varying(100) NOT NULL,
        "ShippingAddress_LastName" character varying(100) NOT NULL,
        "ShippingAddress_Company" character varying(150),
        "ShippingAddress_Street" character varying(200) NOT NULL,
        "ShippingAddress_HouseNumber" character varying(20),
        "ShippingAddress_AddressLine2" character varying(200),
        "ShippingAddress_PostalCode" character varying(16) NOT NULL,
        "ShippingAddress_City" character varying(100) NOT NULL,
        "ShippingAddress_Canton" character varying(2),
        "ShippingAddress_CountryCode" character varying(2) NOT NULL,
        "ShippingAddress_PhoneNumber" character varying(32),
        "BillingAddress_FirstName" character varying(100) NOT NULL,
        "BillingAddress_LastName" character varying(100) NOT NULL,
        "BillingAddress_Company" character varying(150),
        "BillingAddress_Street" character varying(200) NOT NULL,
        "BillingAddress_HouseNumber" character varying(20),
        "BillingAddress_AddressLine2" character varying(200),
        "BillingAddress_PostalCode" character varying(16) NOT NULL,
        "BillingAddress_City" character varying(100) NOT NULL,
        "BillingAddress_Canton" character varying(2),
        "BillingAddress_CountryCode" character varying(2) NOT NULL,
        "BillingAddress_PhoneNumber" character varying(32),
        "GiftListId" uuid,
        "IsGift" boolean NOT NULL,
        "GiftMessage" character varying(500),
        "CustomerNote" character varying(1000),
        "PlacedAt" timestamp with time zone,
        "CancelledAt" timestamp with time zone,
        "CancelReason" character varying(500),
        CONSTRAINT "PK_Orders" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_Orders_AmountDue" CHECK ("AmountDue" = "GrandTotal" - "VoucherTotal"),
        CONSTRAINT "CK_Orders_Totals" CHECK ("GrandTotal" >= 0 AND "VoucherTotal" >= 0 AND "VoucherTotal" <= "GrandTotal"),
        CONSTRAINT "FK_Orders_GiftLists_GiftListId" FOREIGN KEY ("GiftListId") REFERENCES "GiftLists" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Orders_ShippingMethods_ShippingMethodId" FOREIGN KEY ("ShippingMethodId") REFERENCES "ShippingMethods" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Orders_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "CartItems" (
        "Id" uuid NOT NULL,
        "CartId" uuid NOT NULL,
        "ProductVariantId" uuid NOT NULL,
        "Quantity" integer NOT NULL,
        "GiftListItemId" uuid,
        "AddedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_CartItems" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_CartItems_Quantity" CHECK ("Quantity" > 0),
        CONSTRAINT "FK_CartItems_Carts_CartId" FOREIGN KEY ("CartId") REFERENCES "Carts" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_CartItems_GiftListItems_GiftListItemId" FOREIGN KEY ("GiftListItemId") REFERENCES "GiftListItems" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_CartItems_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "CouponRedemptions" (
        "Id" uuid NOT NULL,
        "CouponId" uuid NOT NULL,
        "OrderId" uuid NOT NULL,
        "UserId" uuid,
        "Email" character varying(320) NOT NULL,
        "DiscountAmount" numeric(18,2) NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_CouponRedemptions" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_CouponRedemptions_Coupons_CouponId" FOREIGN KEY ("CouponId") REFERENCES "Coupons" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_CouponRedemptions_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_CouponRedemptions_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "OrderItems" (
        "Id" uuid NOT NULL,
        "OrderId" uuid NOT NULL,
        "ProductVariantId" uuid,
        "ProductName" character varying(300) NOT NULL,
        "VariantName" character varying(150),
        "Sku" character varying(64) NOT NULL,
        "ImageUrl" character varying(1024),
        "UnitPrice" numeric(18,2) NOT NULL,
        "Quantity" integer NOT NULL,
        "DiscountAmount" numeric(18,2) NOT NULL,
        "VatRate" numeric(5,2) NOT NULL,
        "TaxAmount" numeric(18,2) NOT NULL,
        "LineTotal" numeric(18,2) NOT NULL,
        "GiftListItemId" uuid,
        CONSTRAINT "PK_OrderItems" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_OrderItems_Quantity" CHECK ("Quantity" > 0 AND "UnitPrice" >= 0 AND "DiscountAmount" >= 0),
        CONSTRAINT "FK_OrderItems_GiftListItems_GiftListItemId" FOREIGN KEY ("GiftListItemId") REFERENCES "GiftListItems" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_OrderItems_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_OrderItems_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "OrderStatusHistory" (
        "Id" uuid NOT NULL,
        "OrderId" uuid NOT NULL,
        "FromStatus" character varying(32),
        "ToStatus" character varying(32) NOT NULL,
        "Note" character varying(500),
        "ChangedByUserId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_OrderStatusHistory" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_OrderStatusHistory_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Payments" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "OrderId" uuid NOT NULL,
        "Provider" character varying(32) NOT NULL,
        "Method" character varying(32) NOT NULL,
        "Status" character varying(32) NOT NULL,
        "Amount" numeric(18,2) NOT NULL,
        "RefundedAmount" numeric(18,2) NOT NULL,
        "Currency" character varying(3) NOT NULL,
        "ProviderPaymentId" character varying(128),
        "ProviderStatus" character varying(64),
        "FailureCode" character varying(64),
        "FailureMessage" character varying(500),
        "CardBrand" character varying(32),
        "CardLast4" character varying(4),
        "AuthorizedAt" timestamp with time zone,
        "CapturedAt" timestamp with time zone,
        CONSTRAINT "PK_Payments" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_Payments_Amounts" CHECK ("Amount" > 0 AND "RefundedAmount" >= 0 AND "RefundedAmount" <= "Amount"),
        CONSTRAINT "FK_Payments_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Shipments" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "OrderId" uuid NOT NULL,
        "Carrier" character varying(32) NOT NULL,
        "TrackingNumber" character varying(64),
        "TrackingUrl" character varying(1024),
        "Status" character varying(32) NOT NULL,
        "ShippedAt" timestamp with time zone,
        "DeliveredAt" timestamp with time zone,
        CONSTRAINT "PK_Shipments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Shipments_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Vouchers" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "Code" character varying(32) NOT NULL,
        "OwnerUserId" uuid,
        "CampaignId" uuid,
        "Source" character varying(32) NOT NULL,
        "InitialAmount" numeric(18,2) NOT NULL,
        "Balance" numeric(18,2) NOT NULL,
        "Currency" character varying(3) NOT NULL,
        "Status" character varying(32) NOT NULL,
        "ExpiresAt" timestamp with time zone,
        "PurchasedInOrderId" uuid,
        CONSTRAINT "PK_Vouchers" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_Vouchers_Balance" CHECK ("Balance" >= 0 AND "Balance" <= "InitialAmount"),
        CONSTRAINT "CK_Vouchers_InitialAmount" CHECK ("InitialAmount" > 0),
        CONSTRAINT "FK_Vouchers_Orders_PurchasedInOrderId" FOREIGN KEY ("PurchasedInOrderId") REFERENCES "Orders" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Vouchers_Users_OwnerUserId" FOREIGN KEY ("OwnerUserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Vouchers_VoucherCampaigns_CampaignId" FOREIGN KEY ("CampaignId") REFERENCES "VoucherCampaigns" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "ProductReviews" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "ProductId" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "OrderItemId" uuid,
        "Rating" integer NOT NULL,
        "Title" character varying(150),
        "Body" character varying(4000),
        "Language" character varying(2) NOT NULL,
        "Status" character varying(32) NOT NULL,
        CONSTRAINT "PK_ProductReviews" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ProductReviews_Rating" CHECK ("Rating" BETWEEN 1 AND 5),
        CONSTRAINT "FK_ProductReviews_OrderItems_OrderItemId" FOREIGN KEY ("OrderItemId") REFERENCES "OrderItems" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ProductReviews_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ProductReviews_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "ShipmentItems" (
        "Id" uuid NOT NULL,
        "ShipmentId" uuid NOT NULL,
        "OrderItemId" uuid NOT NULL,
        "Quantity" integer NOT NULL,
        CONSTRAINT "PK_ShipmentItems" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ShipmentItems_Quantity" CHECK ("Quantity" > 0),
        CONSTRAINT "FK_ShipmentItems_OrderItems_OrderItemId" FOREIGN KEY ("OrderItemId") REFERENCES "OrderItems" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ShipmentItems_Shipments_ShipmentId" FOREIGN KEY ("ShipmentId") REFERENCES "Shipments" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "ReturnRequests" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "Number" bigint NOT NULL DEFAULT (nextval('"ReturnNumbers"')),
        "OrderId" uuid NOT NULL,
        "Status" character varying(32) NOT NULL,
        "Resolution" character varying(32) NOT NULL,
        "CustomerComment" character varying(1000),
        "StaffNote" character varying(1000),
        "ApprovedAmount" numeric(18,2),
        "StoreCreditVoucherId" uuid,
        "ReceivedAt" timestamp with time zone,
        CONSTRAINT "PK_ReturnRequests" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ReturnRequests_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ReturnRequests_Vouchers_StoreCreditVoucherId" FOREIGN KEY ("StoreCreditVoucherId") REFERENCES "Vouchers" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "VoucherTransactions" (
        "Id" uuid NOT NULL,
        "VoucherId" uuid NOT NULL,
        "Type" character varying(32) NOT NULL,
        "Amount" numeric(18,2) NOT NULL,
        "BalanceAfter" numeric(18,2) NOT NULL,
        "OrderId" uuid,
        "Note" character varying(500),
        "CreatedByUserId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_VoucherTransactions" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_VoucherTransactions_BalanceAfter" CHECK ("BalanceAfter" >= 0),
        CONSTRAINT "FK_VoucherTransactions_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_VoucherTransactions_Vouchers_VoucherId" FOREIGN KEY ("VoucherId") REFERENCES "Vouchers" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "Refunds" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "PaymentId" uuid NOT NULL,
        "ReturnRequestId" uuid,
        "Amount" numeric(18,2) NOT NULL,
        "Reason" character varying(500),
        "Status" character varying(32) NOT NULL,
        "ProviderRefundId" character varying(128),
        "ProcessedAt" timestamp with time zone,
        "CreatedByUserId" uuid,
        CONSTRAINT "PK_Refunds" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_Refunds_Amount" CHECK ("Amount" > 0),
        CONSTRAINT "FK_Refunds_Payments_PaymentId" FOREIGN KEY ("PaymentId") REFERENCES "Payments" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Refunds_ReturnRequests_ReturnRequestId" FOREIGN KEY ("ReturnRequestId") REFERENCES "ReturnRequests" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "ReturnItems" (
        "Id" uuid NOT NULL,
        "ReturnRequestId" uuid NOT NULL,
        "OrderItemId" uuid NOT NULL,
        "Quantity" integer NOT NULL,
        "Reason" character varying(32) NOT NULL,
        "Restock" boolean NOT NULL,
        CONSTRAINT "PK_ReturnItems" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_ReturnItems_Quantity" CHECK ("Quantity" > 0),
        CONSTRAINT "FK_ReturnItems_OrderItems_OrderItemId" FOREIGN KEY ("OrderItemId") REFERENCES "OrderItems" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ReturnItems_ReturnRequests_ReturnRequestId" FOREIGN KEY ("ReturnRequestId") REFERENCES "ReturnRequests" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE TABLE "StockMovements" (
        "Id" uuid NOT NULL,
        "ProductVariantId" uuid NOT NULL,
        "Type" character varying(32) NOT NULL,
        "QuantityChange" integer NOT NULL,
        "OrderId" uuid,
        "PurchaseOrderId" uuid,
        "ReturnRequestId" uuid,
        "Note" character varying(500),
        "CreatedByUserId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        CONSTRAINT "PK_StockMovements" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_StockMovements_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_StockMovements_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_StockMovements_PurchaseOrders_PurchaseOrderId" FOREIGN KEY ("PurchaseOrderId") REFERENCES "PurchaseOrders" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_StockMovements_ReturnRequests_ReturnRequestId" FOREIGN KEY ("ReturnRequestId") REFERENCES "ReturnRequests" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Addresses_UserId" ON "Addresses" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_CartItems_CartId" ON "CartItems" ("CartId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_CartItems_GiftListItemId" ON "CartItems" ("GiftListItemId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_CartItems_ProductVariantId" ON "CartItems" ("ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_Carts_AnonymousId" ON "Carts" ("AnonymousId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Carts_UserId" ON "Carts" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ChildProfiles_UserId" ON "ChildProfiles" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_CouponRedemptions_CouponId_OrderId" ON "CouponRedemptions" ("CouponId", "OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_CouponRedemptions_OrderId" ON "CouponRedemptions" ("OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_CouponRedemptions_UserId" ON "CouponRedemptions" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Coupons_CategoryId" ON "Coupons" ("CategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_Coupons_Code" ON "Coupons" ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_ExternalLogins_Provider_ProviderKey" ON "ExternalLogins" ("Provider", "ProviderKey");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ExternalLogins_UserId" ON "ExternalLogins" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_GiftListItems_GiftListId" ON "GiftListItems" ("GiftListId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_GiftListItems_ProductVariantId" ON "GiftListItems" ("ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_GiftLists_OwnerUserId" ON "GiftLists" ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_GiftLists_ShareCode" ON "GiftLists" ("ShareCode");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_GiftLists_ShippingAddressId" ON "GiftLists" ("ShippingAddressId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_OrderItems_GiftListItemId" ON "OrderItems" ("GiftListItemId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_OrderItems_OrderId" ON "OrderItems" ("OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_OrderItems_ProductVariantId" ON "OrderItems" ("ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Orders_GiftListId" ON "Orders" ("GiftListId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_Orders_OrderNumber" ON "Orders" ("OrderNumber");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Orders_ShippingMethodId" ON "Orders" ("ShippingMethodId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Orders_UserId" ON "Orders" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_OrderStatusHistory_OrderId" ON "OrderStatusHistory" ("OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Payments_OrderId" ON "Payments" ("OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_Payments_Provider_ProviderPaymentId" ON "Payments" ("Provider", "ProviderPaymentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_PaymentWebhookEvents_Provider_EventId" ON "PaymentWebhookEvents" ("Provider", "EventId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ProductReviews_OrderItemId" ON "ProductReviews" ("OrderItemId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_ProductReviews_ProductId_UserId" ON "ProductReviews" ("ProductId", "UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ProductReviews_UserId" ON "ProductReviews" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_PurchaseOrderLines_ProductVariantId" ON "PurchaseOrderLines" ("ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_PurchaseOrderLines_PurchaseOrderId" ON "PurchaseOrderLines" ("PurchaseOrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_PurchaseOrders_Number" ON "PurchaseOrders" ("Number");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_PurchaseOrders_SupplierId" ON "PurchaseOrders" ("SupplierId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Refunds_PaymentId" ON "Refunds" ("PaymentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Refunds_ReturnRequestId" ON "Refunds" ("ReturnRequestId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ReturnItems_OrderItemId" ON "ReturnItems" ("OrderItemId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ReturnItems_ReturnRequestId" ON "ReturnItems" ("ReturnRequestId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_ReturnRequests_Number" ON "ReturnRequests" ("Number");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ReturnRequests_OrderId" ON "ReturnRequests" ("OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ReturnRequests_StoreCreditVoucherId" ON "ReturnRequests" ("StoreCreditVoucherId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ShipmentItems_OrderItemId" ON "ShipmentItems" ("OrderItemId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_ShipmentItems_ShipmentId" ON "ShipmentItems" ("ShipmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Shipments_OrderId" ON "Shipments" ("OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_ShippingMethods_Code" ON "ShippingMethods" ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_ShippingMethodTranslations_ShippingMethodId_Language" ON "ShippingMethodTranslations" ("ShippingMethodId", "Language");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_StockMovements_OrderId" ON "StockMovements" ("OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_StockMovements_ProductVariantId" ON "StockMovements" ("ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_StockMovements_PurchaseOrderId" ON "StockMovements" ("PurchaseOrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_StockMovements_ReturnRequestId" ON "StockMovements" ("ReturnRequestId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_SupplierProducts_ProductVariantId" ON "SupplierProducts" ("ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_SupplierProducts_SupplierId_ProductVariantId" ON "SupplierProducts" ("SupplierId", "ProductVariantId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_UserDocuments_UserId" ON "UserDocuments" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_Users_NormalizedEmail" ON "Users" ("NormalizedEmail");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_VoucherCampaigns_ClaimCode" ON "VoucherCampaigns" ("ClaimCode");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Vouchers_CampaignId" ON "Vouchers" ("CampaignId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_Vouchers_Code" ON "Vouchers" ("Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Vouchers_OwnerUserId" ON "Vouchers" ("OwnerUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_Vouchers_PurchasedInOrderId" ON "Vouchers" ("PurchasedInOrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_VoucherTransactions_OrderId" ON "VoucherTransactions" ("OrderId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_VoucherTransactions_VoucherId" ON "VoucherTransactions" ("VoucherId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE INDEX "IX_WishlistItems_ProductId" ON "WishlistItems" ("ProductId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    CREATE UNIQUE INDEX "IX_WishlistItems_UserId_ProductId" ON "WishlistItems" ("UserId", "ProductId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261017001601_AddFullSchema') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261017001601_AddFullSchema', '9.0.21');
    END IF;
END $EF$;
COMMIT;

