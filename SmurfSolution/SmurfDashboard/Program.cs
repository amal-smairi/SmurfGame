using SmurfDashboard.Forms;

namespace SmurfDashboard;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormGestion());
    }
}
