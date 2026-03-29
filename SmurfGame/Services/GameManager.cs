using Microsoft.EntityFrameworkCore;
using SmurfGameBD.Data;
using SmurfGameBD.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmurfGameBD.Services
{
    public class GameManager
    {
        public static SmurfGameDbContext db = new SmurfGameDbContext();

        // ════════════════════════════════════════════════════════
        //  SMURFS
        // ════════════════════════════════════════════════════════
        public static void AddSmurf(Smurf smurf) { db.Smurfs.Add(smurf); db.SaveChanges(); }
        public static List<Smurf> GetAllSmurfs() => db.Smurfs.Include(s => s.Items).ToList();
        public static Smurf? GetSmurfById(int id) => db.Smurfs.Include(s => s.Items).FirstOrDefault(s => s.Id == id);
        public static void UpdateSmurf(Smurf smurf)
        {
            var ex = db.Smurfs.Find(smurf.Id);
            if (ex == null) return;
            ex.Nom = smurf.Nom; ex.PointsDeVie = smurf.PointsDeVie;
            ex.PositionX = smurf.PositionX; ex.PositionY = smurf.PositionY;
            ex.CouleurBonnet = smurf.CouleurBonnet;
            ex.EstGrandSchtroumpf = smurf.EstGrandSchtroumpf;
            ex.SalsepareilleCollected = smurf.SalsepareilleCollected;
            db.SaveChanges();
        }
        public static void DeleteSmurf(int id) { var ex=db.Smurfs.Find(id); if(ex!=null){db.Smurfs.Remove(ex);db.SaveChanges();} }
        public static void ClearSmurfs() { db.Smurfs.RemoveRange(db.Smurfs); db.SaveChanges(); }
        public static int GetSmurfsCount() => db.Smurfs.Count();

        // ════════════════════════════════════════════════════════
        //  BUGS
        // ════════════════════════════════════════════════════════
        public static void AddSpider(Spider s) { db.Spiders.Add(s); db.SaveChanges(); }
        public static void AddBzzFly(BzzFly b) { db.BzzFlies.Add(b); db.SaveChanges(); }
        public static List<Bug>    GetAllBugs()     => db.Bugs.ToList();
        public static List<Spider> GetAllSpiders()  => db.Spiders.ToList();
        public static List<BzzFly> GetAllBzzFlies() => db.BzzFlies.ToList();
        public static void DeleteBug(int id) { var ex=db.Bugs.Find(id); if(ex!=null){db.Bugs.Remove(ex);db.SaveChanges();} }
        public static void ClearBugs() { db.Bugs.RemoveRange(db.Bugs); db.SaveChanges(); }

        // ════════════════════════════════════════════════════════
        //  ITEMS
        // ════════════════════════════════════════════════════════
        public static void AddItem(Item item) { db.Items.Add(item); db.SaveChanges(); }
        public static List<Item> GetAllItems()      => db.Items.Include(i => i.Smurf).ToList();
        public static List<Item> GetAvailableItems()=> db.Items.Where(i => i.SmurfId == null).ToList();
        public static List<Item> GetItemsBySmurf(int smurfId) => db.Items.Where(i => i.SmurfId == smurfId).ToList();
        public static void DeleteItem(int id) { var ex=db.Items.Find(id); if(ex!=null){db.Items.Remove(ex);db.SaveChanges();} }
        public static void ClearItems() { db.Items.RemoveRange(db.Items); db.SaveChanges(); }

        // ════════════════════════════════════════════════════════
        //  SCORES & LEADERBOARD
        // ════════════════════════════════════════════════════════
        public static void SaveScore(ScoreRecord record)
        {
            try
            {
                db.ScoreRecords.Add(record);
                db.SaveChanges();
                Console.WriteLine($"Score sauvegardé: {record.PlayerName} - {record.Score}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur SaveScore: {ex.Message}\n{ex.InnerException?.Message}");
                throw;
            }
        }

        public static List<ScoreRecord> GetTopScores(int count = 15)
        {
            try
            {
                return db.ScoreRecords
                     .OrderByDescending(s => s.Score)
                     .ThenByDescending(s => s.Level)
                     .Take(count)
                     .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur GetTopScores: {ex.Message}");
                return new List<ScoreRecord>();
            }
        }

        public static List<ScoreRecord> GetScoresByPlayer(string name)
            => db.ScoreRecords
                 .Where(s => s.PlayerName == name)
                 .OrderByDescending(s => s.Score)
                 .ToList();

        public static void ClearScores() { db.ScoreRecords.RemoveRange(db.ScoreRecords); db.SaveChanges(); }

        public static int ComputeScore(int itemsCollected, int level, int hpRestant, int secondsElapsed)
        {
            // Formule de calcul de score :
            // - Base : chaque item vaut 50 pts
            // - Bonus niveau : 100 pts × niveau
            // - Bonus santé : 2 pts par point de vie restant
            // - Bonus temps : pts de temps restants (max 300s) × niveau

            int baseScore   = itemsCollected * 50;                              // Items basiques
            int levelBonus  = level * 100;                                      // Bonus niveau
            int hpBonus     = Math.Max(0, Math.Min(100, hpRestant)) * 2;        // Bonus HP (0-100)
            int timeBonus   = Math.Max(0, 300 - secondsElapsed) * level;        // Bonus temps résidue

            return baseScore + levelBonus + hpBonus + timeBonus;
        }

        // ════════════════════════════════════════════════════════
        //  LOGIQUE JEU
        // ════════════════════════════════════════════════════════
        public static void MoveSmurf(int smurfId, int newX, int newY)
        {
            var smurf = db.Smurfs.Include(s => s.Items).FirstOrDefault(s => s.Id == smurfId);
            if (smurf == null) return;
            smurf.PositionX = newX; smurf.PositionY = newY;
            var itemAt = db.Items.FirstOrDefault(i =>
                i.PositionX == newX && i.PositionY == newY && i.SmurfId == null);
            if (itemAt != null) { ApplyItemEffect(itemAt, smurf); itemAt.SmurfId = smurf.Id; }
            db.SaveChanges();
        }

        public static void ApplyItemEffect(Item item, Smurf smurf)
        {
            if (item is Berry berry)
                smurf.PointsDeVie = Math.Min(100, smurf.PointsDeVie + berry.PointsDeSoin);
            else if (item is RedPotion rp)
                foreach (var s in db.Smurfs.ToList())
                    s.PointsDeVie = Math.Min(100, s.PointsDeVie + rp.PointsDeSoin * 2);
            else if (item is BluePotion bp)
                foreach (var c in db.Creatures.ToList())
                    c.PointsDeVie = Math.Min(100, c.PointsDeVie + bp.PointsDeSoin);
            db.SaveChanges();
        }

        /// <summary>Initialise la partie selon le niveau (difficulté croissante)</summary>
        public static void InitializeGame(Smurf smurf, int level = 1)
        {
            var rand = new Random();
            smurf.PositionX = rand.Next(-5, 5);
            smurf.PositionY = rand.Next(-5, 5);
            AddSmurf(smurf);

            // Items (plus d'items aux niveaux élevés)
            int nbBerry = level;
            for (int i = 0; i < nbBerry; i++)
                AddItem(new Berry { PositionX=rand.Next(-10,11), PositionY=rand.Next(-10,11),
                    PointsDeSoin=rand.Next(1, 11) });

            AddItem(new RedPotion { PositionX=rand.Next(-10,11), PositionY=rand.Next(-10,11),
                PointsDeSoin=rand.Next(10, 51) });

            if (level >= 2)
                AddItem(new BluePotion { PositionX=rand.Next(-10,11), PositionY=rand.Next(-10,11),
                    PointsDeSoin=rand.Next(1, 21) });

            // Bugs (croissance progressive de la difficulté)
            int nbSpiders  = 1 + (level / 3);
            int nbBzzFlies = (level >= 1) ? 1 : 0;  // Au moins 1 buzz au niveau 1
            int dangerMult = Math.Max(1, level - 1);

            for (int i = 0; i < nbSpiders; i++)
                AddSpider(new Spider
                {
                    Nom = $"Araignée {i+1}", PositionX=rand.Next(-10,11), PositionY=rand.Next(-10,11),
                    NiveauDanger = Math.Min(8, 2 + rand.Next(1,3) * dangerMult),
                    EstVenimeux  = level >= 4, Vitesse = Math.Min(3, level / 2 + 1)
                });

            for (int i = 0; i < nbBzzFlies; i++)
                AddBzzFly(new BzzFly
                {
                    Nom = $"BzzFly {i+1}", PositionX=rand.Next(-10,11), PositionY=rand.Next(-10,11),
                    NiveauDanger = Math.Min(7, 2 + rand.Next(1,3) * dangerMult),
                    PeutVoler = true, Bruit = "Bzzzz",
                    VitesseVol = Math.Min(15, 3 + level)
                });

            db.SaveChanges();
        }

        public static void ResetGame()
        {
            ClearItems(); ClearBugs(); ClearSmurfs();
        }

        public static void PrintGameState()
        {
            Console.WriteLine($"Smurfs: {GetSmurfsCount()} | Bugs: {GetAllBugs().Count} | Items: {GetAvailableItems().Count}");
        }
    }
}
