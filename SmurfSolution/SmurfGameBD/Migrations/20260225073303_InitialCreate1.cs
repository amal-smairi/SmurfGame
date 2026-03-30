using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmurfGameBD.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Couleur",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Nom",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "RayonEffet",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "RedPotion_Couleur",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "TypeBaie",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Valeur",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "NiveauSagesse",
                table: "Creatures");

            migrationBuilder.DropColumn(
                name: "TypeToile",
                table: "Creatures");

            migrationBuilder.RenameColumn(
                name: "PeutGrimper",
                table: "Creatures",
                newName: "PossedeSiteWebActif");

            migrationBuilder.RenameColumn(
                name: "NombrePattes",
                table: "Creatures",
                newName: "SalsepareilleCollected");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SalsepareilleCollected",
                table: "Creatures",
                newName: "NombrePattes");

            migrationBuilder.RenameColumn(
                name: "PossedeSiteWebActif",
                table: "Creatures",
                newName: "PeutGrimper");

            migrationBuilder.AddColumn<string>(
                name: "Couleur",
                table: "Items",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Items",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Nom",
                table: "Items",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RayonEffet",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RedPotion_Couleur",
                table: "Items",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TypeBaie",
                table: "Items",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Valeur",
                table: "Items",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NiveauSagesse",
                table: "Creatures",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TypeToile",
                table: "Creatures",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
