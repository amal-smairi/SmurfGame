using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmurfGame.Data;
using SmurfGame.Model;



namespace SmurfGame.Services
{
    /// <summary>
    /// Gestionnaire principal du jeu La Forêt Magique.
    /// Contient toutes les méthodes de gameplay : placement, déplacement,
    /// collecte d'items, combats et gestion de la santé.
    /// </summary>
    public class GameManager
    {
        private readonly SmurfGameDbContext _context;
        private readonly Random _random = new Random();

        // Plage de coordonnées initiales pour le niveau facile
        private const int CoordMin = -10;
        private const int CoordMax = 10;

        public GameManager(SmurfGameDbContext context)
        {
            _context = context;
        }

        // ════════════════════════════════════════════════════════════════
        //  INITIALISATION
        // ════════════════════════════════════════════════════════════════

        /// <summary>
        /// Initialise une nouvelle partie : place un Schtroumpf, des bugs et des items
        /// sur la grille avec des coordonnées aléatoires dans [-10, 10].
        /// </summary>
        public void InitializeGame(string smurfName, int bugCount, int itemCount)
        {
            // Créer le Schtroumpf joueur
            var smurf = new Smurf
            {
                Name = smurfName,
                Health = 100,
                X = RandomCoord(),
                Y = RandomCoord()
            };
            _context.Smurfs.Add(smurf);

            // Placer des bugs aléatoires (Spider ou BzzFly)
            for (int i = 0; i < bugCount; i++)
            {
                Creature bug = _random.Next(2) == 0
                    ? new Spider { Name = "Spider_" + i, Health = 50, AttackDamage = 10, MoveRange = 1.0, X = RandomCoord(), Y = RandomCoord() }
                    : new BzzFly { Name = "BzzFly_" + i, Health = 40, AttackDamage = 8, MoveRange = 2.0, X = RandomCoord(), Y = RandomCoord() };
                _context.Creatures.Add(bug);
            }

            // Placer des items aléatoires (RedPotion, BluePotion ou Berry)
            for (int i = 0; i < itemCount; i++)
            {
                Item item = _random.Next(3) switch
                {
                    0 => new RedPotion { Name = "RedPotion_" + i, X = RandomCoord(), Y = RandomCoord() },
                    1 => new BluePotion { Name = "BluePotion_" + i, X = RandomCoord(), Y = RandomCoord() },
                    _ => new Berry { Name = "Berry_" + i, X = RandomCoord(), Y = RandomCoord() }
                };
                _context.Items.Add(item);
            }

            _context.SaveChanges();
            Console.WriteLine($"Partie initialisée : {smurfName} entre dans la forêt !");
        }

        // ════════════════════════════════════════════════════════════════
        //  DÉPLACEMENT
        // ════════════════════════════════════════════════════════════════

        /// <summary>
        /// Déplace un Schtroumpf vers de nouvelles coordonnées.
        /// Après le déplacement, vérifie la collecte d'items et les collisions avec des bugs.
        /// </summary>
        public void MoveSmurf(int smurfId, double newX, double newY)
        {
            var smurf = _context.Smurfs.Find(smurfId);
            if (smurf == null || !smurf.IsAlive)
            {
                Console.WriteLine("Schtroumpf introuvable ou mort.");
                return;
            }

            smurf.X = newX;
            smurf.Y = newY;
            _context.SaveChanges();

            Console.WriteLine($"{smurf.Name} se déplace vers ({newX}, {newY}).");

            // Vérifier collecte d'items et collisions
            CheckItemPickup(smurf);
            CheckBugCollision(smurf);
        }

        /// <summary>
        /// Déplace tous les bugs d'un pas aléatoire dans la forêt (IA simplifiée).
        /// </summary>
        public void MoveAllBugs()
        {
            var bugs = _context.Bugs.ToList();
            foreach (var bug in bugs)
            {
                if (!bug.IsAlive) continue;

                double direction = _random.NextDouble() * 2 * Math.PI;
                bug.X += bug.MoveRange * Math.Cos(direction);
                bug.Y += bug.MoveRange * Math.Sin(direction);
            }
            _context.SaveChanges();
            Console.WriteLine("Tous les bugs se sont déplacés.");
        }

        // ════════════════════════════════════════════════════════════════
        //  ITEMS & EFFETS
        // ════════════════════════════════════════════════════════════════

        /// <summary>
        /// Vérifie si le Schtroumpf se trouve sur un item et applique son effet.
        /// Un item est "ramassé" si la distance avec le Schtroumpf est inférieure à 0.5.
        /// </summary>
        public void CheckItemPickup(Smurf smurf)
        {
            var nearbyItems = _context.Items
                .Where(i => !i.IsConsumed && Distance(smurf.X, smurf.Y, i.X, i.Y) < 0.5)
                .ToList();

            foreach (var item in nearbyItems)
            {
                ApplyItemEffect(item, smurf);
            }
        }

        /// <summary>
        /// Applique l'effet d'un item sur une créature selon son type.
        /// </summary>
        public void ApplyItemEffect(Item item, Creature trigger)
        {
            if (item.IsConsumed) return;

            switch (item)
            {
                case RedPotion redPotion:
                    // La Potion Rouge ne soigne QUE les Schtroumpfs
                    if (trigger is Smurf smurf)
                    {
                        int totalHeal = (int)(redPotion.HealAmount * redPotion.Amplifier);
                        HealCreature(smurf, totalHeal);
                        Console.WriteLine($"Potion Rouge : {smurf.Name} récupère {totalHeal} PV !");
                        item.IsConsumed = true;
                    }
                    else
                    {
                        Console.WriteLine("La Potion Rouge n'a aucun effet sur les non-Schtroumpfs.");
                    }
                    break;

                case BluePotion bluePotion:
                    // La Potion Bleue soigne TOUTES les créatures de la forêt
                    ApplyBluePotionGlobal(bluePotion);
                    break;

                case Berry berry:
                    // La baie soigne n'importe quelle créature
                    HealCreature(trigger, berry.HealAmount);
                    Console.WriteLine($"Baie : {trigger.Name} récupère {berry.HealAmount} PV !");
                    item.IsConsumed = true;
                    break;
            }

            _context.SaveChanges();
        }

        /// <summary>
        /// Applique l'effet global de la Potion Bleue : soigne toutes les créatures vivantes.
        /// </summary>
        private void ApplyBluePotionGlobal(BluePotion bluePotion)
        {
            var allCreatures = _context.Creatures.Where(c => c.IsAlive).ToList();
            foreach (var creature in allCreatures)
            {
                HealCreature(creature, bluePotion.GlobalHealAmount);
            }
            bluePotion.IsConsumed = true;
            _context.SaveChanges();
            Console.WriteLine($"Potion Bleue : toutes les créatures récupèrent {bluePotion.GlobalHealAmount} PV !");
        }

        // ════════════════════════════════════════════════════════════════
        //  COMBATS
        // ════════════════════════════════════════════════════════════════

        /// <summary>
        /// Vérifie si un Schtroumpf entre en collision avec un bug et déclenche un combat.
        /// </summary>
        public void CheckBugCollision(Smurf smurf)
        {
            var nearbyBugs = _context.Bugs
                .Where(b => b.IsAlive && Distance(smurf.X, smurf.Y, b.X, b.Y) < 0.5)
                .ToList();

            foreach (var bug in nearbyBugs)
            {
                Fight(smurf, bug);
            }
        }

        /// <summary>
        /// Simule un combat entre un Schtroumpf et un Bug.
        /// Le Schtroumpf attaque en premier (dégâts = Level * 10), le bug riposte ensuite.
        /// </summary>
        public void Fight(Smurf smurf, Bug bug)
        {
            Console.WriteLine($"--- Combat : {smurf.Name} VS {bug.Name} ---");

            // Attaque du Schtroumpf
            int smurfDamage = smurf.Level * 10;
            TakeDamage(bug, smurfDamage);
            Console.WriteLine($"{smurf.Name} inflige {smurfDamage} dégâts à {bug.Name}. PV restants : {bug.Health}");

            // Riposte du Bug si encore en vie
            if (bug.IsAlive)
            {
                TakeDamage(smurf, bug.AttackDamage);
                Console.WriteLine($"{bug.Name} inflige {bug.AttackDamage} dégâts à {smurf.Name}. PV restants : {smurf.Health}");
            }
            else
            {
                Console.WriteLine($"{bug.Name} est vaincu !");
            }

            _context.SaveChanges();
        }

        // ════════════════════════════════════════════════════════════════
        //  SANTÉ
        // ════════════════════════════════════════════════════════════════

        /// <summary>
        /// Soigne une créature d'un certain nombre de points de vie.
        /// </summary>
        public void HealCreature(Creature creature, int amount)
        {
            creature.Health += amount;
            _context.SaveChanges();
        }

        /// <summary>
        /// Inflige des dégâts à une créature. Si sa santé tombe à 0, elle meurt.
        /// </summary>
        public void TakeDamage(Creature creature, int damage)
        {
            creature.Health -= damage;
            if (creature.Health <= 0)
            {
                creature.Health = 0;
                creature.IsAlive = false;
                Console.WriteLine($"{creature.Name} est mort !");
            }
            _context.SaveChanges();
        }

        // ════════════════════════════════════════════════════════════════
        //  AFFICHAGE / ÉTAT DU JEU
        // ════════════════════════════════════════════════════════════════

        /// <summary>
        /// Affiche l'état actuel de toutes les créatures sur la grille.
        /// </summary>
        public void DisplayGameState()
        {
            Console.WriteLine("\n══════════════ ÉTAT DE LA FORÊT ══════════════");

            var smurfs = _context.Smurfs.ToList();
            Console.WriteLine("── Schtroumpfs ─────────────────────────────");
            foreach (var s in smurfs)
                Console.WriteLine($"  [{(s.IsAlive ? "Vivant" : "Mort")}] {s.Name} | PV: {s.Health} | Pos: ({s.X:F1}, {s.Y:F1}) | Niveau: {s.Level}");

            var bugs = _context.Bugs.ToList();
            Console.WriteLine("── Bugs ─────────────────────────────────────");
            foreach (var b in bugs)
                Console.WriteLine($"  [{(b.IsAlive ? "Vivant" : "Mort")}] {b.Name} ({b.GetType().Name}) | PV: {b.Health} | Pos: ({b.X:F1}, {b.Y:F1})");

            var items = _context.Items.ToList();
            Console.WriteLine("── Objets ───────────────────────────────────");
            foreach (var i in items)
                Console.WriteLine($"  [{(i.IsConsumed ? "Utilisé" : "Disponible")}] {i.Name} ({i.GetType().Name}) | Pos: ({i.X:F1}, {i.Y:F1})");

            Console.WriteLine("═════════════════════════════════════════════\n");
        }

        /// <summary>
        /// Vérifie si la partie est terminée (tous les Schtroumpfs sont morts).
        /// </summary>
        public bool IsGameOver()
        {
            return !_context.Smurfs.Any(s => s.IsAlive);
        }

        // ════════════════════════════════════════════════════════════════
        //  CRUD – SCHTROUMPFS
        // ════════════════════════════════════════════════════════════════

        /// <summary>Récupère tous les Schtroumpfs en vie.</summary>
        public List<Smurf> GetAliveSmufs()
            => _context.Smurfs.Where(s => s.IsAlive).ToList();

        /// <summary>Récupère un Schtroumpf par son identifiant.</summary>
        public Smurf? GetSmurfById(int id)
            => _context.Smurfs.Find(id);

        /// <summary>Ajoute un nouveau Schtroumpf à la base de données.</summary>
        public void AddSmurf(Smurf smurf)
        {
            _context.Smurfs.Add(smurf);
            _context.SaveChanges();
        }

        /// <summary>Supprime un Schtroumpf de la base de données.</summary>
        public void RemoveSmurf(int smurfId)
        {
            var smurf = _context.Smurfs.Find(smurfId);
            if (smurf != null)
            {
                _context.Smurfs.Remove(smurf);
                _context.SaveChanges();
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  CRUD – BUGS
        // ════════════════════════════════════════════════════════════════

        /// <summary>Récupère tous les bugs encore en vie.</summary>
        public List<Bug> GetAliveBugs()
            => _context.Bugs.Where(b => b.IsAlive).ToList();

        /// <summary>Ajoute un bug sur la grille.</summary>
        public void AddBug(Bug bug)
        {
            _context.Bugs.Add(bug);
            _context.SaveChanges();
        }

        // ════════════════════════════════════════════════════════════════
        //  CRUD – ITEMS
        // ════════════════════════════════════════════════════════════════

        /// <summary>Récupère tous les items non encore consommés.</summary>
        public List<Item> GetAvailableItems()
            => _context.Items.Where(i => !i.IsConsumed).ToList();

        /// <summary>Ajoute un item sur la grille.</summary>
        public void AddItem(Item item)
        {
            _context.Items.Add(item);
            _context.SaveChanges();
        }

        // ════════════════════════════════════════════════════════════════
        //  UTILITAIRES
        // ════════════════════════════════════════════════════════════════

        /// <summary>Génère une coordonnée aléatoire dans [-10, 10].</summary>
        private double RandomCoord()
            => _random.Next(CoordMin, CoordMax + 1);

        /// <summary>Calcule la distance euclidienne entre deux points.</summary>
        private static double Distance(double x1, double y1, double x2, double y2)
            => Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
    }
}
