using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BabyShop.DatabaseMigration.Migrations
{
    /// <inheritdoc />
    public partial class AddPayrexxAndOrderEmails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Payments",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.CreateTable(
                name: "OrderEmails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Resends = table.Column<int>(type: "integer", nullable: false),
                    Attempts = table.Column<int>(type: "integer", nullable: false),
                    NextAttemptAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    SentAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastError = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderEmails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderEmails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderEmails_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId_OpenPayrexx",
                table: "Payments",
                column: "OrderId",
                unique: true,
                filter: "\"Provider\" = 'Payrexx' AND \"Status\" = 'Pending'");

            migrationBuilder.CreateIndex(
                name: "IX_OrderEmails_OrderId_Kind",
                table: "OrderEmails",
                columns: new[] { "OrderId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderEmails_PaymentId",
                table: "OrderEmails",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderEmails_Status_NextAttemptAt",
                table: "OrderEmails",
                columns: new[] { "Status", "NextAttemptAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderEmails");

            migrationBuilder.DropIndex(
                name: "IX_Payments_OrderId_OpenPayrexx",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Payments");
        }
    }
}
