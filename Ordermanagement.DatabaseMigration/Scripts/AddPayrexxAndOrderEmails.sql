START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230020055_AddPayrexxAndOrderEmails') THEN
    CREATE TABLE "OrderEmails" (
        "Id" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL DEFAULT (now()),
        "UpdatedAt" timestamp with time zone,
        "OrderId" uuid NOT NULL,
        "PaymentId" uuid NOT NULL,
        "Kind" character varying(32) NOT NULL,
        "Status" character varying(32) NOT NULL,
        "Resends" integer NOT NULL,
        "Attempts" integer NOT NULL,
        "NextAttemptAt" timestamp with time zone NOT NULL,
        "SentAt" timestamp with time zone,
        "LastError" character varying(500),
        CONSTRAINT "PK_OrderEmails" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_OrderEmails_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_OrderEmails_Payments_PaymentId" FOREIGN KEY ("PaymentId") REFERENCES "Payments" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230020055_AddPayrexxAndOrderEmails') THEN
    CREATE UNIQUE INDEX "IX_Payments_OrderId_OpenPayrexx" ON "Payments" ("OrderId") WHERE "Provider" = 'Payrexx' AND "Status" = 'Pending';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230020055_AddPayrexxAndOrderEmails') THEN
    CREATE UNIQUE INDEX "IX_OrderEmails_OrderId_Kind" ON "OrderEmails" ("OrderId", "Kind");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230020055_AddPayrexxAndOrderEmails') THEN
    CREATE INDEX "IX_OrderEmails_PaymentId" ON "OrderEmails" ("PaymentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230020055_AddPayrexxAndOrderEmails') THEN
    CREATE INDEX "IX_OrderEmails_Status_NextAttemptAt" ON "OrderEmails" ("Status", "NextAttemptAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230020055_AddPayrexxAndOrderEmails') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261230020055_AddPayrexxAndOrderEmails', '9.0.21');
    END IF;
END $EF$;
COMMIT;

