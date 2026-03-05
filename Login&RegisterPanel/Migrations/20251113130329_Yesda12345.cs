using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Login_RegisterPanel.Migrations
{
    /// <inheritdoc />
    public partial class Yesda12345 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students",
                schema: "public");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Sales",
                table: "Students");

            migrationBuilder.EnsureSchema(
                name: "Jwt");

            migrationBuilder.RenameColumn(
                name: "Role",
                schema: "Sales",
                table: "Students",
                newName: "Subject");

            migrationBuilder.RenameColumn(
                name: "Phone",
                schema: "Sales",
                table: "Students",
                newName: "School");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                schema: "Sales",
                table: "Students",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "LastName",
                schema: "Sales",
                table: "Students",
                newName: "Mark");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                schema: "Sales",
                table: "Students",
                newName: "Class");

            migrationBuilder.AddColumn<int>(
                name: "Age",
                schema: "Sales",
                table: "Students",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "Jwt",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FirstName = table.Column<string>(type: "text", nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false),
                    Phone = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users",
                schema: "Jwt");

            migrationBuilder.DropColumn(
                name: "Age",
                schema: "Sales",
                table: "Students");

            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.RenameColumn(
                name: "Subject",
                schema: "Sales",
                table: "Students",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "School",
                schema: "Sales",
                table: "Students",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "Sales",
                table: "Students",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "Mark",
                schema: "Sales",
                table: "Students",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "Class",
                schema: "Sales",
                table: "Students",
                newName: "FirstName");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Sales",
                table: "Students",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Students",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Age = table.Column<int>(type: "integer", nullable: false),
                    Class = table.Column<string>(type: "text", nullable: false),
                    Mark = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    School = table.Column<string>(type: "text", nullable: false),
                    Subject = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });
        }
    }
}
