using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnoclinicOffices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class renamecreatoruserid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Offices",
                newName: "CreatorUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatorUserId",
                table: "Offices",
                newName: "UserId");
        }
    }
}
