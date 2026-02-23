using System.Windows;
using GouveActivatorPro.Core;

namespace GouveActivatorPro
{
    public partial class App : Application
    {
        public static AppController AppController { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            AppController = new AppController();
            AppController.Initialize();
        }
    }
}
