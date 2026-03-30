using SmurfForestGame.Forms;

namespace SmurfForestGame;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainMenuForm());
    }
}
