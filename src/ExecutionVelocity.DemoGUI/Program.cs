using ExecutionVelocity.Core;
using ExecutionVelocity.Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Windows.Forms;

namespace ExecutionVelocity.DemoGUI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.SystemAware);
        System.Windows.Forms.Application.EnableVisualStyles();
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddConsole());
        services.AddCoreServices();
        services.AddApplicationServices();

        var serviceProvider = services.BuildServiceProvider();

        System.Windows.Forms.Application.Run(new MainForm(serviceProvider));
    }
}
