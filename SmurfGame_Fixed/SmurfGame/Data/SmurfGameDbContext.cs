using Microsoft.EntityFrameworkCore;
using SmurfGameBD.Model;

namespace SmurfGameBD.Data
{
    public class SmurfGameDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Creature>()
                .HasDiscriminator<string>("CreatureType")
                .HasValue<Smurf>("Smurf")
                .HasValue<Spider>("Spider")
                .HasValue<BzzFly>("BzzFly");

            modelBuilder.Entity<Item>()
                .HasDiscriminator<string>("ItemType")
                .HasValue<Berry>("Berry")
                .HasValue<RedPotion>("RedPotion")
                .HasValue<BluePotion>("BluePotion");

            modelBuilder.Entity<Item>()
               .HasOne(i => i.Smurf)
               .WithMany(s => s.Items)
               .HasForeignKey(i => i.SmurfId)
               .IsRequired(false);

            // SmurfType stocké comme int
            modelBuilder.Entity<Smurf>()
                .Property(s => s.TypeSmurf)
                .HasConversion<int>();

            modelBuilder.Entity<ScoreRecord>()
                .Property(s => s.TypeSmurf)
                .HasConversion<int>();
        }

        public DbSet<Creature>    Creatures    { get; set; }
        public DbSet<Smurf>       Smurfs       { get; set; }
        public DbSet<Bug>         Bugs         { get; set; }
        public DbSet<Spider>      Spiders      { get; set; }
        public DbSet<BzzFly>      BzzFlies     { get; set; }
        public DbSet<Item>        Items        { get; set; }
        public DbSet<Berry>       Berries      { get; set; }
        public DbSet<RedPotion>   RedPotions   { get; set; }
        public DbSet<BluePotion>  BluePotions  { get; set; }
        public DbSet<ScoreRecord> ScoreRecords { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "server=(LocalDB)\\MSSQLLocalDB;Initial Catalog=SmurfGameDB10;Integrated Security=true");
        }

        /// <summary>Crée la DB si elle n'existe pas (schéma complet avec TypeSmurf)</summary>
        public static void EnsureCreated()
        {
            using var ctx = new SmurfGameDbContext();
            ctx.Database.EnsureCreated();
        }

        /// <summary>Supprime et recrée la DB — utile si le schéma a changé</summary>
        public static void RecreateDatabase()
        {
            using var ctx = new SmurfGameDbContext();
            ctx.Database.EnsureDeleted();
            ctx.Database.EnsureCreated();
        }
    }
}
