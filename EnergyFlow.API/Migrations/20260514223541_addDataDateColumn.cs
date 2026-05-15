using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnergyFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class addDataDateColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "EnergyMarketData",
                newName: "DataDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DataDate",
                table: "EnergyMarketData",
                newName: "Date");
        }
    }
}
