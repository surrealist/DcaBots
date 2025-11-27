using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DcaBots.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBotAmount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "amount",
                table: "bots",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "amount",
                table: "bots");
        }
    }
}
