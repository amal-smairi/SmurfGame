using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SmurfForestGame.Data;

namespace SmurfForestGame.Migrations;

[DbContext(typeof(ForestGameContext))]
partial class ForestGameContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder mb)
    {
#pragma warning disable 612, 618
        mb.HasAnnotation("ProductVersion", "6.0.0");

        mb.Entity("SmurfForestGame.Models.Score", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd()
             .HasColumnType("INTEGER");
            b.Property<int>("BerriesEaten").HasColumnType("INTEGER");
            b.Property<int>("DurationSeconds").HasColumnType("INTEGER");
            b.Property<string>("PlayerName").IsRequired().HasMaxLength(50).HasColumnType("TEXT");
            b.Property<int>("Points").HasDefaultValue(0).HasColumnType("INTEGER");
            b.Property<int>("PotionsUsed").HasColumnType("INTEGER");
            b.Property<DateTime>("PlayedAt").HasDefaultValueSql("datetime('now')").HasColumnType("TEXT");
            b.Property<int>("SmurfType").HasColumnType("INTEGER");
            b.Property<bool>("Won").HasColumnType("INTEGER");
            b.HasKey("Id");
            b.ToTable("Scores");
        });
#pragma warning restore 612, 618
    }
}
