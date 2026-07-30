using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddPublicationImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Newspapers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Newspapers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublisherLogoUrl",
                table: "Newspapers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Magazines",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Magazines",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublisherLogoUrl",
                table: "Magazines",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Newspapers");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Newspapers");

            migrationBuilder.DropColumn(
                name: "PublisherLogoUrl",
                table: "Newspapers");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Magazines");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Magazines");

            migrationBuilder.DropColumn(
                name: "PublisherLogoUrl",
                table: "Magazines");
        }
    }
}
