using GouveActivatorPro.Core;
using GouveActivatorPro.Modules;
using GouveActivatorPro.Services;

namespace GouveActivatorPro.Core
{
    public class AppController
    {
        public ProgressService ProgressService { get; }
        public ActivatorsModule Activators { get; }
        public SoftwareInstaller Installer { get; }
        public SystemCleaner Cleaner { get; }
        public AntivirusChecker Antivirus { get; }
        public WindowsVersion DetectedVersion { get; private set; }

        public AppController()
        {
            ProgressService = new ProgressService();
            Activators = new ActivatorsModule(ProgressService);
            Installer = new SoftwareInstaller(ProgressService);
            Cleaner = new SystemCleaner(ProgressService);
            Antivirus = new AntivirusChecker(ProgressService);

            DetectedVersion = SystemDetector.DetectWindowsVersion();
        }

        public void Initialize()
        {
            if (!SystemDetector.IsAdministrator())
            {
                System.Windows.MessageBox.Show(
                    "Esta aplicação requer permissões de administrador!",
                    "Erro",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
            }

            ProgressService.Reset();
        }
    }
}
