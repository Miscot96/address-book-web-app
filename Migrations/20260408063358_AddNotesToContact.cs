using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AddressBookWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddNotesToContact : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Contacts",
                type: "TEXT",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Contacts");
        }
    }
}
