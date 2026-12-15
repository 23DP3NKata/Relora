using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Relora.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AllowSeveralAuctionsPerLot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_auctions_LotId",
                table: "auctions");

            migrationBuilder.CreateIndex(
                name: "IX_auctions_LotId",
                table: "auctions",
                column: "LotId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_auctions_LotId",
                table: "auctions");

            migrationBuilder.CreateIndex(
                name: "IX_auctions_LotId",
                table: "auctions",
                column: "LotId",
                unique: true);
        }
    }
}
