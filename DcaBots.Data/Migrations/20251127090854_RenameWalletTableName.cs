using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DcaBots.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameWalletTableName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_wallet_bots_bot_id",
                table: "wallet");

            migrationBuilder.DropForeignKey(
                name: "fk_wallet_users_user_id",
                table: "wallet");

            migrationBuilder.DropPrimaryKey(
                name: "pk_wallet",
                table: "wallet");

            migrationBuilder.RenameTable(
                name: "wallet",
                newName: "wallets");

            migrationBuilder.RenameIndex(
                name: "ix_wallet_user_id",
                table: "wallets",
                newName: "ix_wallets_user_id");

            migrationBuilder.RenameIndex(
                name: "ix_wallet_bot_id",
                table: "wallets",
                newName: "ix_wallets_bot_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_wallets",
                table: "wallets",
                column: "wallet_id");

            migrationBuilder.AddForeignKey(
                name: "fk_wallets_bots_bot_id",
                table: "wallets",
                column: "bot_id",
                principalTable: "bots",
                principalColumn: "bot_id");

            migrationBuilder.AddForeignKey(
                name: "fk_wallets_users_user_id",
                table: "wallets",
                column: "user_id",
                principalTable: "users",
                principalColumn: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_wallets_bots_bot_id",
                table: "wallets");

            migrationBuilder.DropForeignKey(
                name: "fk_wallets_users_user_id",
                table: "wallets");

            migrationBuilder.DropPrimaryKey(
                name: "pk_wallets",
                table: "wallets");

            migrationBuilder.RenameTable(
                name: "wallets",
                newName: "wallet");

            migrationBuilder.RenameIndex(
                name: "ix_wallets_user_id",
                table: "wallet",
                newName: "ix_wallet_user_id");

            migrationBuilder.RenameIndex(
                name: "ix_wallets_bot_id",
                table: "wallet",
                newName: "ix_wallet_bot_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_wallet",
                table: "wallet",
                column: "wallet_id");

            migrationBuilder.AddForeignKey(
                name: "fk_wallet_bots_bot_id",
                table: "wallet",
                column: "bot_id",
                principalTable: "bots",
                principalColumn: "bot_id");

            migrationBuilder.AddForeignKey(
                name: "fk_wallet_users_user_id",
                table: "wallet",
                column: "user_id",
                principalTable: "users",
                principalColumn: "user_id");
        }
    }
}
