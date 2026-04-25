using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CakeStore.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameRealeaseDateToReleaseDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RealeaseDate",
                table: "Cakes",
                newName: "ReleaseDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReleaseDate",
                table: "Cakes",
                newName: "RealeaseDate");
        }
    }
}
