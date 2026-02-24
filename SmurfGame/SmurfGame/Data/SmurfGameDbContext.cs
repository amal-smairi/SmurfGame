using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmurfGame.Model;

namespace SmurfGame.Data
{
    public class SmurfGameDbContext : DbContext
    {
        // ── DbSets ──────────────────────────────────────────────────────────
        public DbSet<Creature> Creatures { get; set; } = null!;
        public DbSet<Smurf> Smurfs { get; set; } = null!;
        public DbSet<Bug> Bugs { get; set; } = null!;
        public DbSet<Spider> Spiders { get; set; } = null!;
        public DbSet<BzzFly> BzzFlies { get; set; } = null!;

        public DbSet<Item> Items { get; set; } = null!;
        public DbSet<RedPotion> RedPotions { get; set; } = null!;
        public DbSet<BluePotion> BluePotions { get; set; } = null!;
        public DbSet<Berry> Berries { get; set; } = null!;

        // ── Connexion ────────────────────────────────────────────────────────
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(@"server=(LocalDB)\MSSQLLocalDB;Initial Catalog=SmurfGameDB;Integrated Security=true")
                .LogTo(Console.WriteLine);
        }

        // ── Modèle ───────────────────────────────────────────────────────────
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── Hiérarchie Creature (TPH) ────────────────────────────────────
            // Une seule table "Creatures" avec colonne discriminante "CreatureType"
            modelBuilder.Entity<Creature>()
                .HasDiscriminator<string>("CreatureType")
                .HasValue<Smurf>("Smurf")
                .HasValue<Spider>("Spider")
                .HasValue<BzzFly>("BzzFly");

            modelBuilder.Entity<Creature>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Creature>()
                .Property(c => c.Health)
                .HasDefaultValue(100);

            modelBuilder.Entity<Creature>()
                .Property(c => c.X)
                .HasColumnType("float");

            modelBuilder.Entity<Creature>()
                .Property(c => c.Y)
                .HasColumnType("float");

            // Smurf
            modelBuilder.Entity<Smurf>()
                .Property(s => s.Level)
                .HasDefaultValue(1);

            modelBuilder.Entity<Smurf>()
                .Property(s => s.IsLeader)
                .HasDefaultValue(false);

            modelBuilder.Entity<Smurf>()
                .Property(s => s.SalsepareilleCollected)
                .HasDefaultValue(0);

            // Bug
            modelBuilder.Entity<Bug>()
                .Property(b => b.AttackDamage)
                .HasDefaultValue(10);

            modelBuilder.Entity<Bug>()
                .Property(b => b.MoveRange)
                .HasDefaultValue(1.0)
                .HasColumnType("float");

            // Spider
            modelBuilder.Entity<Spider>()
                .Property(s => s.HasActiveWeb)
                .HasDefaultValue(false);

            modelBuilder.Entity<Spider>()
                .Property(s => s.WebDuration)
                .HasDefaultValue(0);

            // BzzFly
            modelBuilder.Entity<BzzFly>()
                .Property(b => b.IsFlying)
                .HasDefaultValue(true);

            modelBuilder.Entity<BzzFly>()
                .Property(b => b.FlySpeedMultiplier)
                .HasDefaultValue(1.5)
                .HasColumnType("float");

            // ── Hiérarchie Item (TPH) ────────────────────────────────────────
            // Une seule table "Items" avec colonne discriminante "ItemType"
            modelBuilder.Entity<Item>()
                .HasDiscriminator<string>("ItemType")
                .HasValue<RedPotion>("RedPotion")
                .HasValue<BluePotion>("BluePotion")
                .HasValue<Berry>("Berry");

            modelBuilder.Entity<Item>()
                .Property(i => i.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Item>()
                .Property(i => i.X)
                .HasColumnType("float");

            modelBuilder.Entity<Item>()
                .Property(i => i.Y)
                .HasColumnType("float");

            modelBuilder.Entity<Item>()
                .Property(i => i.IsConsumed)
                .HasDefaultValue(false);

            // RedPotion
            modelBuilder.Entity<RedPotion>()
                .Property(r => r.HealAmount)
                .HasDefaultValue(30);

            modelBuilder.Entity<RedPotion>()
                .Property(r => r.Amplifier)
                .HasDefaultValue(2.0)
                .HasColumnType("float");

            // BluePotion
            modelBuilder.Entity<BluePotion>()
                .Property(b => b.GlobalHealAmount)
                .HasDefaultValue(10);

            // Berry
            modelBuilder.Entity<Berry>()
                .Property(b => b.HealAmount)
                .HasDefaultValue(15);
        }
    }
}

