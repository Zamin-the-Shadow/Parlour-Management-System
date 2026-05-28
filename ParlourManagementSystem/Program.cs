using ParlourManagementSystem.Forms;

namespace ParlourManagementSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new FormLogin());
    }
}
