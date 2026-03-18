using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.data.migration
{
    /// <inheritdoc />
    public partial class changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastDev",
                table: "Stocks",
                newName: "LastDiv");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastDiv",
                table: "Stocks",
                newName: "LastDev");
        }
    }
}
