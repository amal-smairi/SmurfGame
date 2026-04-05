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
            ex.TypeSmurf = smurf.TypeSmurf;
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
            int baseScore   = itemsCollected * 50;
            int levelBonus  = level * 100;
            int hpBonus     = hpRestant * 2;
            int timeBonus   = Math.Max(0, 300 - secondsElapsed) * level;
            return baseScore + levelBonus + hpBonus + timeBonus;
        }

        // ════════════════════════════════════════════════════════
        //  STATS PAR TYPE DE SMURF
        // ════════════════════════════════════════════════════════
        /// <summary>Retourne les HP de départ selon le type</summary>
        public static int GetStartHp(SmurfType type) => type switch
        {
            SmurfType.Hefty     => 200,
            SmurfType.Brainy    => 100,
            SmurfType.Smurfette => 120,
            SmurfType.Papa      => 150,
            _                   => 100
        };

        /// <summary>Retourne le multiplicateur de soin Berry selon le type</summary>
        public static float GetBerryHealMultiplier(SmurfType type) => type switch
        {
            SmurfType.Smurfette => 1.5f,
            _                   => 1.0f
        };

        /// <summary>Retourne le multiplicateur Blue Potion selon le type</summary>
        public static float GetBluePotionMultiplier(SmurfType type) => type switch
        {
            SmurfType.Papa => 2.0f,
            _              => 1.0f
        };

        /// <summary>Retourne l'intervalle de déplacement du smurf (ms) selon le type</summary>
        public static int GetMoveInterval(SmurfType type) => type switch
        {
            SmurfType.Brainy => 60,
            SmurfType.Hefty  => 180,
            _                => 100
        };

        /// <summary>Retourne le multiplicateur de dégâts smurf selon le type (capacité de résistance)</summary>
        public static float GetDamageMultiplier(SmurfType type) => type switch
        {
            SmurfType.Hefty => 0.5f,   // Costaud prend moins de dégâts
            SmurfType.Brainy => 1.2f,  // Brainy prend plus de dégâts
            _                => 1.0f
        };

        /// <summary>HP max selon le type</summary>
        public static int GetMaxHp(SmurfType type) => GetStartHp(type);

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
            int maxHp = GetMaxHp(smurf.TypeSmurf);
            if (item is Berry berry)
            {
                int heal = (int)(berry.PointsDeSoin * GetBerryHealMultiplier(smurf.TypeSmurf));
                smurf.PointsDeVie = Math.Min(maxHp, smurf.PointsDeVie + heal);
            }
            else if (item is RedPotion rp)
            {
                // FIX Bug 4: RedPotion soigne UNIQUEMENT le smurf actuel (pas tous les smurfs)
                smurf.PointsDeVie = Math.Min(maxHp, smurf.PointsDeVie + rp.PointsDeSoin * 2);
            }
            else if (item is BluePotion bp)
            {
                // FIX Bug 3: BluePotion soignait toutes les Creatures (bugs inclus!).
                // Correction : soigne uniquement le smurf actuel avec le bonus Papa
                int heal = (int)(bp.PointsDeSoinGlobal * GetBluePotionMultiplier(smurf.TypeSmurf));
                smurf.PointsDeVie = Math.Min(maxHp, smurf.PointsDeVie + heal);
            }
            db.SaveChanges();
        }

        /// <summary>Initialise la partie automatiquement selon le type de smurf et le niveau</summary>
        public static Smurf AutoInitializeGame(SmurfType type, string playerName, int level = 1)
        {
            var rand = new Random();
            int startHp = GetStartHp(type);
            string couleur = type switch
            {
                SmurfType.Hefty     => "Blanc",
                SmurfType.Brainy    => "Blanc",
                SmurfType.Smurfette => "Blanc",
                SmurfType.Papa      => "Rouge",
                _                   => "Blanc"
            };
            bool grandSchtroumpf = (type == SmurfType.Papa);

            var smurf = new Smurf
            {
                Nom = playerName,
                PointsDeVie = startHp,
                PositionX = 0, PositionY = 0,
                CouleurBonnet = couleur,
                EstGrandSchtroumpf = grandSchtroumpf,
                TypeSmurf = type,
                Items = new List<Item?>()
            };

            AddSmurf(smurf);
            GenerateLevelContent(level, rand);
            db.SaveChanges();
            return smurf;
        }

        public static void GenerateLevelContent(int level, Random? rand = null)
        {
            rand ??= new Random();

            // Items (plus d'items aux niveaux élevés)
            for (int i = 0; i < level; i++)
                AddItem(new Berry { PositionX = 0, PositionY = 0, PointsDeSoin = rand.Next(1, 11) });
            AddItem(new RedPotion { PositionX = 0, PositionY = 0, PointsDeSoin = rand.Next(10, 51) });
            if (level >= 2)
                AddItem(new BluePotion { PositionX = 0, PositionY = 0, PointsDeSoinGlobal = rand.Next(1, 21) });

            // Bugs
            int nbSpiders  = 1 + (level / 3);
            int nbBzzFlies = (level >= 1) ? 1 : 0;
            int dangerMult = Math.Max(1, level - 1);

            for (int i = 0; i < nbSpiders; i++)
                AddSpider(new Spider
                {
                    Nom = $"Araignée {i+1}", PositionX = 0, PositionY = 0,
                    NiveauDanger = Math.Min(8, 2 + rand.Next(1,3) * dangerMult),
                    EstVenimeux  = level >= 4, Vitesse = Math.Min(3, level / 2 + 1)
                });

            for (int i = 0; i < nbBzzFlies; i++)
                AddBzzFly(new BzzFly
                {
                    Nom = $"BzzFly {i+1}", PositionX = 0, PositionY = 0,
                    NiveauDanger = Math.Min(7, 2 + rand.Next(1,3) * dangerMult),
                    PeutVoler = true, Bruit = "Bzzzz",
                    VitesseVol = Math.Min(15, 3 + level)
                });
        }

        /// <summary>Initialise la partie selon le niveau (ancienne méthode, compatibilité)</summary>
        public static void InitializeGame(Smurf smurf, int level = 1)
        {
            var rand = new Random();
            smurf.PositionX = rand.Next(-5, 5);
            smurf.PositionY = rand.Next(-5, 5);
            AddSmurf(smurf);
            GenerateLevelContent(level, rand);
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
