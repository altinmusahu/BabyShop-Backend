`START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230213815_AddStockAlerts') THEN
    CREATE TABLE "StockAlerts" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "ProductVariantId" uuid NOT NULL,
        "Email" character varying(320) NOT NULL,
        "Language" character varying(5) NOT NULL,
        "Status" character varying(32) NOT NULL,
        "Restarts" integer NOT NULL,
        "Attempts" integer NOT NULL,
        "NextAttemptAt" timestamp with time zone NOT NULL,
        "SentAt" timestamp with time zone,
        "LastError" character varying(500),
        CONSTRAINT "PK_StockAlerts" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_StockAlerts_ProductVariants_ProductVariantId" FOREIGN KEY ("ProductVariantId") REFERENCES "ProductVariants" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230213815_AddStockAlerts') THEN
    CREATE UNIQUE INDEX "IX_StockAlerts_ProductVariantId_Email" ON "StockAlerts" ("ProductVariantId", "Email") WHERE "Status" <> 'Sent';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230213815_AddStockAlerts') THEN
    CREATE INDEX "IX_StockAlerts_Status_NextAttemptAt" ON "StockAlerts" ("Status", "NextAttemptAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230213815_AddStockAlerts') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261230213815_AddStockAlerts', '9.0.21');
    END IF;
END $EF$;
COMMIT;

`