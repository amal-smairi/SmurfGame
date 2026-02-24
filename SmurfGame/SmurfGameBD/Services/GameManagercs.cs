using Microsoft.EntityFrameworkCore;
using SmurfGameBD.Data;
using SmurfGameBD.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmurfGameBD.Services
{
    public class GameManagercs
    {
        public static SmurfGameDbContext db = new SmurfGameDbContext();

        // ════════════════════════════════════════════════════════
        //                     SMURFS
        // ════════════════════════════════════════════════════════

        /// <summary>Ajouter un nouveau Smurf en DB</summary>
        public static void AddSmurf(Smurf smurf)
        {
            db.Smurfs.Add(smurf);
            db.SaveChanges();
        }

        /// <summary>Récupérer tous les Smurfs avec leurs items collectés</summary>
        public static List<Smurf> GetAllSmurfs()
        {
            return db.Smurfs.Include(s => s.Items).ToList();
        }

        /// <summary>Récupérer un Smurf par son Id</summary>
        public static Smurf? GetSmurfById(int id)
        {
            return db.Smurfs.Include(s => s.Items).FirstOrDefault(s => s.Id == id);
        }

        /// <summary>Mettre à jour un Smurf existant</summary>
        public static void UpdateSmurf(Smurf smurf)
        {
            Smurf? existing = db.Smurfs.Find(smurf.Id);
            if (existing != null)
            {
                existing.Nom = smurf.Nom;
                existing.PointsDeVie = smurf.PointsDeVie;
                existing.PositionX = smurf.PositionX;
                existing.PositionY = smurf.PositionY;
                existing.CouleurBonnet = smurf.CouleurBonnet;
                existing.NiveauSagesse = smurf.NiveauSagesse;
                existing.EstGrandSchtroumpf = smurf.EstGrandSchtroumpf;
                db.SaveChanges();
            }
        }

        /// <summary>Supprimer un Smurf par son Id</summary>
        public static void DeleteSmurf(int id)
        {
            Smurf? existing = db.Smurfs.Find(id);
            if (existing != null)
            {
                db.Smurfs.Remove(existing);
                db.SaveChanges();
            }
        }

        /// <summary>Vider tous les Smurfs de la DB</summary>
        public static void ClearSmurfs()
        {
            db.Smurfs.RemoveRange(db.Smurfs);
            db.SaveChanges();
        }

        /// <summary>Compter le nombre de Smurfs</summary>
        public static int GetSmurfsCount()
        {
            return db.Smurfs.Count();
        }

        // ════════════════════════════════════════════════════════
        //                      BUGS
        // ════════════════════════════════════════════════════════

        /// <summary>Ajouter un Spider en DB</summary>
        public static void AddSpider(Spider spider)
        {
            db.Spiders.Add(spider);
            db.SaveChanges();
        }

        /// <summary>Ajouter un BzzFly en DB</summary>
        public static void AddBzzFly(BzzFly bzzFly)
        {
            db.BzzFlies.Add(bzzFly);
            db.SaveChanges();
        }

        /// <summary>Récupérer tous les Bugs (Spider + BzzFly)</summary>
        public static List<Bug> GetAllBugs()
        {
            return db.Bugs.ToList();
        }

        /// <summary>Récupérer tous les Spiders</summary>
        public static List<Spider> GetAllSpiders()
        {
            return db.Spiders.ToList();
        }

        /// <summary>Récupérer tous les BzzFlies</summary>
        public static List<BzzFly> GetAllBzzFlies()
        {
            return db.BzzFlies.ToList();
        }

        /// <summary>Supprimer un Bug par son Id</summary>
        public static void DeleteBug(int id)
        {
            Bug? existing = db.Bugs.Find(id);
            if (existing != null)
            {
                db.Bugs.Remove(existing);
                db.SaveChanges();
            }
        }

        /// <summary>Vider tous les Bugs de la DB</summary>
        public static void ClearBugs()
        {
            db.Bugs.RemoveRange(db.Bugs);
            db.SaveChanges();
        }

        // ════════════════════════════════════════════════════════
        //                      ITEMS
        // ════════════════════════════════════════════════════════

        /// <summary>Ajouter un Item en DB</summary>
        public static void AddItem(Item item)
        {
            db.Items.Add(item);
            db.SaveChanges();
        }

        /// <summary>Récupérer tous les Items avec leur Smurf propriétaire</summary>
        public static List<Item> GetAllItems()
        {
            return db.Items.Include(i => i.Smurf).ToList();
        }

        /// <summary>Récupérer les Items non encore collectés (SmurfId == null)</summary>
        public static List<Item> GetAvailableItems()
        {
            return db.Items.Where(i => i.SmurfId == null).ToList();
        }

        /// <summary>Récupérer les Items collectés par un Smurf spécifique</summary>
        public static List<Item> GetItemsBySmurf(int smurfId)
        {
            return db.Items.Where(i => i.SmurfId == smurfId).ToList();
        }

        /// <summary>Supprimer un Item par son Id</summary>
        public static void DeleteItem(int id)
        {
            Item? existing = db.Items.Find(id);
            if (existing != null)
            {
                db.Items.Remove(existing);
                db.SaveChanges();
            }
        }

        /// <summary>Vider tous les Items de la DB</summary>
        public static void ClearItems()
        {
            db.Items.RemoveRange(db.Items);
            db.SaveChanges();
        }

        // ════════════════════════════════════════════════════════
        //               LOGIQUE DU JEU
        // ════════════════════════════════════════════════════════

        /// <summary>
        /// Déplacer un Smurf vers une nouvelle position
        /// Vérifie si un Item se trouve à la position cible et applique l'effet
        /// </summary>
        public static void MoveSmurf(int smurfId, int newX, int newY)
        {
            Smurf? smurf = db.Smurfs.Include(s => s.Items).FirstOrDefault(s => s.Id == smurfId);
            if (smurf == null) return;

            // Déplacer le Smurf
            smurf.PositionX = newX;
            smurf.PositionY = newY;

            // Vérifier si un Item est à la même position
            Item? itemAtPosition = db.Items.FirstOrDefault(i =>
                i.PositionX == newX &&
                i.PositionY == newY &&
                i.SmurfId == null); // seulement les items non collectés

            if (itemAtPosition != null)
            {
                // Appliquer l'effet de l'item
                ApplyItemEffect(itemAtPosition, smurf);

                // Le Smurf collecte l'item
                itemAtPosition.SmurfId = smurf.Id;
            }

            db.SaveChanges();
        }

        /// <summary>
        /// Appliquer l'effet d'un Item selon son type
        /// Berry      → soigne le Smurf qui marche dessus
        /// RedPotion  → soigne uniquement les Smurfs (effet amplifié)
        /// BluePotion → soigne TOUTES les créatures de la forêt
        /// </summary>
        public static void ApplyItemEffect(Item item, Smurf smurf)
        {
            if (item is Berry berry)
            {
                // Soigne le Smurf qui marche dessus
                smurf.PointsDeVie = Math.Min(100, smurf.PointsDeVie + berry.PointsDeSoin);
            }
            else if (item is RedPotion redPotion)
            {
                // Soigne uniquement les Smurfs, effet amplifié x2
                List<Smurf> allSmurfs = db.Smurfs.ToList();
                foreach (Smurf s in allSmurfs)
                {
                    s.PointsDeVie = Math.Min(100, s.PointsDeVie + redPotion.PointsDeSoin * 2);
                }
            }
            else if (item is BluePotion bluePotion)
            {
                // Soigne TOUTES les créatures (Smurfs + Bugs)
                List<Creature> allCreatures = db.Creatures.ToList();
                foreach (Creature c in allCreatures)
                {
                    c.PointsDeVie = Math.Min(100, c.PointsDeVie + bluePotion.PointsDeSoinGlobal);
                }
            }

            db.SaveChanges();
        }

        /// <summary>
        /// Placer aléatoirement les Items et les Bugs sur la grille (-10 à 10)
        /// Appelé au début d'une nouvelle partie
        /// </summary>
        public static void InitializeGame(Smurf smurf)
        {
            Random rand = new Random();

            // Placer le Smurf à une position aléatoire
            smurf.PositionX = rand.Next(-10, 11);
            smurf.PositionY = rand.Next(-10, 11);
            AddSmurf(smurf);

            // Placer quelques Items aléatoirement
            AddItem(new Berry
            {
                Nom = "Baie Rouge",
                PositionX = rand.Next(-10, 11),
                PositionY = rand.Next(-10, 11),
                PointsDeSoin = rand.Next(1, 11),
                TypeBaie = "Rouge"
            });

            AddItem(new RedPotion
            {
                Nom = "Potion Rouge",
                PositionX = rand.Next(-10, 11),
                PositionY = rand.Next(-10, 11),
                PointsDeSoin = rand.Next(10, 51),
                Couleur = "Rouge"
            });

            AddItem(new BluePotion
            {
                Nom = "Potion Bleue",
                PositionX = rand.Next(-10, 11),
                PositionY = rand.Next(-10, 11),
                PointsDeSoinGlobal = rand.Next(1, 21),
                Couleur = "Bleue"
            });

            // Placer quelques Bugs aléatoirement
            AddSpider(new Spider
            {
                Nom = "Araignée",
                PositionX = rand.Next(-10, 11),
                PositionY = rand.Next(-10, 11),
                NiveauDanger = rand.Next(1, 11),
                NombrePattes = 8,
                TypeToile = "Classique"
            });

            AddBzzFly(new BzzFly
            {
                Nom = "BzzFly",
                PositionX = rand.Next(-10, 11),
                PositionY = rand.Next(-10, 11),
                NiveauDanger = rand.Next(1, 11),
                PeutVoler = true,
                Bruit = "Bzzzz"
            });

            db.SaveChanges();
        }

        /// <summary>
        /// Réinitialiser complètement la partie (vider toutes les tables)
        /// </summary>
        public static void ResetGame()
        {
            ClearItems();
            ClearBugs();
            ClearSmurfs();
        }

        /// <summary>
        /// Afficher l'état actuel du jeu (pour debug)
        /// </summary>
        public static void PrintGameState()
        {
            Console.WriteLine("===== ÉTAT DE LA FORÊT =====");
            Console.WriteLine($"Smurfs : {GetSmurfsCount()}");
            foreach (var s in GetAllSmurfs())
                Console.WriteLine($"  - {s.Nom} | HP: {s.PointsDeVie} | Pos: ({s.PositionX}, {s.PositionY}) | Items: {s.Items.Count}");

            Console.WriteLine($"Bugs : {GetAllBugs().Count}");
            foreach (var b in GetAllBugs())
                Console.WriteLine($"  - {b.Nom} | HP: {b.PointsDeVie} | Pos: ({b.PositionX}, {b.PositionY})");

            Console.WriteLine($"Items disponibles : {GetAvailableItems().Count}");
            foreach (var i in GetAvailableItems())
                Console.WriteLine($"  - {i.Nom} | Pos: ({i.PositionX}, {i.PositionY})");
        }
    }
}

