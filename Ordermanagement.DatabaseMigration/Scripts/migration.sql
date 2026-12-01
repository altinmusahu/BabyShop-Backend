START TRANSACTION;
ALTER TABLE "Products" ADD "SupplierId" uuid;

CREATE INDEX "IX_Products_SupplierId" ON "Products" ("SupplierId");

ALTER TABLE "Products" ADD CONSTRAINT "FK_Products_Suppliers_SupplierId" FOREIGN KEY ("SupplierId") REFERENCES "Suppliers" ("Id") ON DELETE CASCADE;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261201000329_AddedSupplierIdInOrder', '9.0.21');

COMMIT;

