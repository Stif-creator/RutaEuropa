using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RutaEuropa.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "UserRequirementProgress",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSizeBytes",
                table: "UserRequirementProgress",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OriginalFileName",
                table: "UserRequirementProgress",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewNote",
                table: "UserRequirementProgress",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                table: "UserRequirementProgress",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewerName",
                table: "UserRequirementProgress",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "UserRequirementProgress",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "StoredFileName",
                table: "UserRequirementProgress",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadedAt",
                table: "UserRequirementProgress",
                type: "datetime2",
                nullable: true);

            // Regla nueva: un requisito solo está cumplido si el asesor APRUEBA el documento.
            // Los "checks" que el estudiante marcaba solo (sin archivo) vuelven a "Falta subir" (Status = 0).
            migrationBuilder.Sql("UPDATE [UserRequirementProgress] SET [IsCompleted] = 0, [CompletedAt] = NULL, [Status] = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "UserRequirementProgress");

            migrationBuilder.DropColumn(
                name: "FileSizeBytes",
                table: "UserRequirementProgress");

            migrationBuilder.DropColumn(
                name: "OriginalFileName",
                table: "UserRequirementProgress");

            migrationBuilder.DropColumn(
                name: "ReviewNote",
                table: "UserRequirementProgress");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                table: "UserRequirementProgress");

            migrationBuilder.DropColumn(
                name: "ReviewerName",
                table: "UserRequirementProgress");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "UserRequirementProgress");

            migrationBuilder.DropColumn(
                name: "StoredFileName",
                table: "UserRequirementProgress");

            migrationBuilder.DropColumn(
                name: "UploadedAt",
                table: "UserRequirementProgress");
        }
    }
}
