using SmurfGameBD.Data;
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
                // EnsureCreated crée la DB si elle n'existe pas.
                // Si vous avez une ancienne DB sans TypeSmurf/DureeSecondes,
                // utilisez RecreateDatabase() au lieu de EnsureCreated() une seule fois.
                SmurfGameDbContext.EnsureCreated();
            }
            catch (Exception ex)
            {
                var result = MessageBox.Show(
                    $"Impossible de se connecter à la base de données.\n\n" +
                    $"Vérifiez que SQL Server LocalDB est installé.\n\n" +
                    $"Détail : {ex.Message}\n\n" +
                    $"Voulez-vous recréer la base de données ? (⚠ Toutes les données seront perdues)",
                    "Erreur base de données",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        SmurfGameDbContext.RecreateDatabase();
                    }
                    catch (Exception ex2)
                    {
                        MessageBox.Show(
                            $"Impossible de recréer la base.\n\nDétail : {ex2.Message}",
                            "Erreur fatale", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            Application.Run(new MainMenuForm());
        }
    }
}
