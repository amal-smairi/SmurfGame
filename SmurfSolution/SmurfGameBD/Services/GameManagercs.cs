using Microsoft.EntityFrameworkCore;
using SmurfGameBD.Data;
using SmurfGameBD.Model;

namespace SmurfGameBD.Services
{
    /// <summary>
    /// Service CRUD complet – logique Items conforme au PDF :
    ///   Berry      → soigne la créature qui marche dessus
    ///   RedPotion  → même effet qu'une Berry amplifiée, UNIQUEMENT sur les Smurfs
    ///   BluePotion → soigne TOUTES les créatures de la forêt
    /// </summary>
    public class GameManagercs
    {
        public static SmurfGameDbContext db = new SmurfGameDbContext();

        // ══════════════════════════════ SMURFS ══════════════════════════════
        public static void AddSmurf(Smurf smurf)       { db.Smurfs.Add(smurf); db.SaveChanges(); }
        public static List<Smurf> GetAllSmurfs()        => db.Smurfs.Include(s => s.Items).ToList();
        public static Smurf? GetSmurfById(int id)       => db.Smurfs.Include(s => s.Items).FirstOrDefault(s => s.Id == id);
        public static int    GetSmurfsCount()           => db.Smurfs.Count();

        public static void UpdateSmurf(Smurf smurf)
        {
            var e = db.Smurfs.Find(smurf.Id);
            if (e == null) return;
            e.Nom = smurf.Nom; e.PointsDeVie = smurf.PointsDeVie;
            e.PositionX = smurf.PositionX; e.PositionY = smurf.PositionY;
            e.CouleurBonnet = smurf.CouleurBonnet; e.EstGrandSchtroumpf = smurf.EstGrandSchtroumpf;
            db.SaveChanges();
        }
        public static void DeleteSmurf(int id)
        { var e = db.Smurfs.Find(id); if (e != null) { db.Smurfs.Remove(e); db.SaveChanges(); } }
        public static void ClearSmurfs()
        { db.Smurfs.RemoveRange(db.Smurfs); db.SaveChanges(); }

        // ══════════════════════════════ BUGS ════════════════════════════════
        public static void AddSpider(Spider s)   { db.Spiders.Add(s);  db.SaveChanges(); }
        public static void AddBzzFly(BzzFly b)   { db.BzzFlies.Add(b); db.SaveChanges(); }
        public static List<Bug>    GetAllBugs()    => db.Bugs.ToList();
        public static List<Spider> GetAllSpiders() => db.Spiders.ToList();
        public static List<BzzFly> GetAllBzzFlies()=> db.BzzFlies.ToList();
        public static void DeleteBug(int id)
        { var e = db.Bugs.Find(id); if (e != null) { db.Bugs.Remove(e); db.SaveChanges(); } }
        public static void ClearBugs()
        { db.Bugs.RemoveRange(db.Bugs); db.SaveChanges(); }

        // ══════════════════════════════ ITEMS ═══════════════════════════════
        public static void AddItem(Item item)    { db.Items.Add(item); db.SaveChanges(); }
        public static List<Item> GetAllItems()   => db.Items.Include(i => i.Smurf).ToList();
        public static List<Item> GetAvailableItems() => db.Items.Where(i => i.SmurfId == null).ToList();
        public static List<Item> GetItemsBySmurf(int smurfId) => db.Items.Where(i => i.SmurfId == smurfId).ToList();
        public static void DeleteItem(int id)
        { var e = db.Items.Find(id); if (e != null) { db.Items.Remove(e); db.SaveChanges(); } }
        public static void ClearItems()
        { db.Items.RemoveRange(db.Items); db.SaveChanges(); }

        // ══════════════════════════ LOGIQUE JEU ═════════════════════════════
        /// <summary>Déplace un Smurf et applique l'effet de l'item à la destination.</summary>
        public static void MoveSmurf(int smurfId, int newX, int newY)
        {
            var smurf = db.Smurfs.Include(s => s.Items).FirstOrDefault(s => s.Id == smurfId);
            if (smurf == null) return;
            smurf.PositionX = newX;
            smurf.PositionY = newY;

            var item = db.Items.FirstOrDefault(i => i.PositionX == newX && i.PositionY == newY && i.SmurfId == null);
            if (item != null) { ApplyItemEffect(item, smurf); item.SmurfId = smurf.Id; }
            db.SaveChanges();
        }

        /// <summary>
        /// Applique l'effet d'un Item — conforme au sujet PDF :
        ///   Berry      → soigne la créature qui marche dessus (+PointsDeSoin)
        ///   RedPotion  → même effet qu'une Berry MAIS amplifiée, UNIQUEMENT sur les Smurfs
        ///   BluePotion → soigne TOUTES les créatures de la forêt
        /// </summary>
        public static void ApplyItemEffect(Item item, Smurf activateur)
        {
            if (item is Berry berry)
                activateur.PointsDeVie = Math.Min(100, activateur.PointsDeVie + berry.PointsDeSoin);
            else if (item is RedPotion red)
                activateur.PointsDeVie = Math.Min(100, activateur.PointsDeVie + red.PointsDeSoin);
            else if (item is BluePotion blue)
                foreach (var c in db.Creatures.ToList())
                    c.PointsDeVie = Math.Min(100, c.PointsDeVie + blue.PointsDeSoinGlobal);
            db.SaveChanges();
        }

        /// <summary>Initialise une partie avec un Smurf + bugs + items aléatoires (-10 à 10).</summary>
        public static void InitializeGame(Smurf smurf)
        {
            var rnd = new Random();
            smurf.PositionX = rnd.Next(-10, 11); smurf.PositionY = rnd.Next(-10, 11);
            AddSmurf(smurf);
            AddItem(new Berry    { PositionX = rnd.Next(-10,11), PositionY = rnd.Next(-10,11), PointsDeSoin = rnd.Next(1,11) });
            AddItem(new RedPotion{ PositionX = rnd.Next(-10,11), PositionY = rnd.Next(-10,11), PointsDeSoin = rnd.Next(10,51) });
            AddItem(new BluePotion{ PositionX=rnd.Next(-10,11), PositionY=rnd.Next(-10,11), PointsDeSoinGlobal=rnd.Next(1,21) });
            AddSpider(new Spider { Nom="Araignée", PointsDeVie=100, PositionX=rnd.Next(-10,11), PositionY=rnd.Next(-10,11), NiveauDanger=rnd.Next(1,11), Vitesse=rnd.Next(1,4) });
            AddBzzFly(new BzzFly { Nom="BzzFly",  PointsDeVie=100, PositionX=rnd.Next(-10,11), PositionY=rnd.Next(-10,11), NiveauDanger=rnd.Next(1,11), PeutVoler=true, Bruit="Bzzzz", Vitesse=rnd.Next(1,4), VitesseVol=rnd.Next(1,11) });
            db.SaveChanges();
        }

        public static void ResetGame() { ClearItems(); ClearBugs(); ClearSmurfs(); }
    }
}
