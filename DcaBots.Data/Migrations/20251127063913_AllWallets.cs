using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DcaBots.Data.Migrations
{
    /// <inheritdoc />
    public partial class AllWallets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "wallet",
                columns: table => new
                {
                    wallet_id = table.Column<Guid>(type: "uuid", nullable: false),
                    symbol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    available_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    bot_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_wallet", x => x.wallet_id);
                    table.ForeignKey(
                        name: "fk_wallet_bots_bot_id",
                        column: x => x.bot_id,
                        principalTable: "bots",
                        principalColumn: "bot_id");
                    table.ForeignKey(
                        name: "fk_wallet_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_wallet_bot_id",
                table: "wallet",
                column: "bot_id");

            migrationBuilder.CreateIndex(
                name: "ix_wallet_user_id",
                table: "wallet",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "wallet");
        }
    }
}
