using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmurfGameBD.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Creatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PointsDeVie = table.Column<int>(type: "int", nullable: false),
                    PositionX = table.Column<int>(type: "int", nullable: false),
                    PositionY = table.Column<int>(type: "int", nullable: false),
                    CreatureType = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    NiveauDanger = table.Column<int>(type: "int", nullable: true),
                    EstVenimeux = table.Column<bool>(type: "bit", nullable: true),
                    Vitesse = table.Column<int>(type: "int", nullable: true),
                    VitesseVol = table.Column<int>(type: "int", nullable: true),
                    PeutVoler = table.Column<bool>(type: "bit", nullable: true),
                    Bruit = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TypeToile = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NombrePattes = table.Column<int>(type: "int", nullable: true),
                    PeutGrimper = table.Column<bool>(type: "bit", nullable: true),
                    CouleurBonnet = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NiveauSagesse = table.Column<int>(type: "int", nullable: true),
                    EstGrandSchtroumpf = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Creatures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PositionX = table.Column<int>(type: "int", nullable: false),
                    PositionY = table.Column<int>(type: "int", nullable: false),
                    Valeur = table.Column<int>(type: "int", nullable: false),
                    SmurfId = table.Column<int>(type: "int", nullable: true),
                    ItemType = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    PointsDeSoin = table.Column<int>(type: "int", nullable: true),
                    TypeBaie = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    PointsDeSoinGlobal = table.Column<int>(type: "int", nullable: true),
                    Couleur = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RayonEffet = table.Column<int>(type: "int", nullable: true),
                    RedPotion_PointsDeSoin = table.Column<int>(type: "int", nullable: true),
                    RedPotion_Couleur = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_Creatures_SmurfId",
                        column: x => x.SmurfId,
                        principalTable: "Creatures",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Items_SmurfId",
                table: "Items",
                column: "SmurfId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Creatures");
        }
    }
}
