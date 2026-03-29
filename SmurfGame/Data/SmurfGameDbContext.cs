using Microsoft.EntityFrameworkCore;
using SmurfGameBD.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmurfGameBD.Data
{
    public class SmurfGameDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===== Héritage Creature : TPH =====
            modelBuilder.Entity<Creature>()
                .HasDiscriminator<string>("CreatureType")
                .HasValue<Smurf>("Smurf")
                .HasValue<Spider>("Spider")
                .HasValue<BzzFly>("BzzFly");

            // ===== Héritage Item : TPH =====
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
        }

        public DbSet<Creature> Creatures { get; set; }
        public DbSet<Smurf> Smurfs { get; set; }
        public DbSet<Bug> Bugs { get; set; }
        public DbSet<Spider> Spiders { get; set; }
        public DbSet<BzzFly> BzzFlies { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Berry> Berries { get; set; }
        public DbSet<RedPotion> RedPotions { get; set; }
        public DbSet<BluePotion> BluePotions { get; set; }
        public DbSet<ScoreRecord> ScoreRecords { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=(LocalDB)\\MSSQLLocalDB;Initial Catalog=SmurfGameDB;Integrated Security=true");
        }

        public static void EnsureCreated()
        {
            using var ctx = new SmurfGameDbContext();
            ctx.Database.EnsureCreated();
        }

        public static void RecreateDatabase()
        {
            using var ctx = new SmurfGameDbContext();
            ctx.Database.EnsureDeleted();
            ctx.Database.EnsureCreated();
        }
    }
}