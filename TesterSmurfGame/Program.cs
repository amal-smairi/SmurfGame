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
                SmurfGameDbContext.EnsureCreated();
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
    }
}
