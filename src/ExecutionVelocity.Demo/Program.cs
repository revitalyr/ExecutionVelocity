using System.Windows.Forms;

namespace ExecutionVelocity.Demo;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.SystemAware);
        System.Windows.Forms.Application.EnableVisualStyles();
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

        // Show standalone demo form
        System.Windows.Forms.Application.Run(new StandaloneDemoForm());
    }
}
