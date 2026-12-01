using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RutaEuropa.Migrations
{
    /// <inheritdoc />
    public partial class AddPhonePrefix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhonePrefix",
                table: "StudentProfiles",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhonePrefix",
                table: "StudentProfiles");
        }
    }
}
