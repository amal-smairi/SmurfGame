using SmurfGameBD.Data;
using SmurfGameBD.Model;
using SmurfGameBD.Services;
using System;
using System.Windows.Forms;

namespace TesterSmurfGame
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            try
            {
                SmurfGameDbContext.EnsureCreated();
                AddTestScores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Impossible de se connecter à la base de données.\n\n" +
                    $"Vérifiez que SQL Server LocalDB est installé.\n\nDétail : {ex.Message}",
                    "Erreur base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Application.Run(new Form1());
        }

        private static void AddTestScores()
        {
            // Vérifier si des scores existent déjà
            if (GameManager.GetTopScores(1).Count > 0) return;

            // Ajouter des scores de test
            var testScores = new[]
            {
                new ScoreRecord { PlayerName = "Papa Schtroumpf", Score = 5420, Level = 5, HpRestant = 85, DatePartie = DateTime.Now.AddDays(-3), CouleurBonnet = "Blanc" },
                new ScoreRecord { PlayerName = "Schtroumpf Costaud", Score = 4890, Level = 4, HpRestant = 42, DatePartie = DateTime.Now.AddDays(-2), CouleurBonnet = "Bleu" },
                new ScoreRecord { PlayerName = "Schtroumpf Malchanceux", Score = 3250, Level = 3, HpRestant = 15, DatePartie = DateTime.Now.AddDays(-1), CouleurBonnet = "Rouge" },
                new ScoreRecord { PlayerName = "Schtroumpf Volant", Score = 2800, Level = 2, HpRestant = 60, DatePartie = DateTime.Now, CouleurBonnet = "Bleu" },
                new ScoreRecord { PlayerName = "Schtroumpf Paresseux", Score = 1500, Level = 1, HpRestant = 30, DatePartie = DateTime.Now, CouleurBonnet = "Bleu" }
            };

            foreach (var score in testScores)
            {
                GameManager.SaveScore(score);
            }
        }
    }
}
