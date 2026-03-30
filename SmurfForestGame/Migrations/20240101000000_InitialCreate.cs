using Microsoft.EntityFrameworkCore.Migrations;

namespace SmurfForestGame.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder m)
    {
        m.CreateTable(
            name: "Scores",
            columns: t => new
            {
                Id              = t.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                PlayerName      = t.Column<string>(maxLength: 50, nullable: false),
                SmurfType       = t.Column<int>(nullable: false),
                Points          = t.Column<int>(nullable: false, defaultValue: 0),
                BerriesEaten    = t.Column<int>(nullable: false),
                PotionsUsed     = t.Column<int>(nullable: false),
                Won             = t.Column<bool>(nullable: false),
                DurationSeconds = t.Column<int>(nullable: false),
                PlayedAt        = t.Column<DateTime>(nullable: false, defaultValueSql: "datetime('now')")
            },
            constraints: t => t.PrimaryKey("PK_Scores", x => x.Id));
    }

    protected override void Down(MigrationBuilder m)
        => m.DropTable("Scores");
}
