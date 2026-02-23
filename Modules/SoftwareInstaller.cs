using GouveActivatorPro.Services;
using System.Threading.Tasks;

namespace GouveActivatorPro.Modules
{
    public class SoftwareInstaller
    {
        private readonly ProgressService _progressService;

        public SoftwareInstaller(ProgressService progressService)
        {
            _progressService = progressService;
        }

        public async Task<bool> InstallAsync(string packageId, string displayName)
        {
            _progressService.UpdateStatus($"Instalando {displayName}...");

            string command = $"winget install {packageId} -e --silent";
            var (success, output) = await PowerShellService.RunAsync(command);

            _progressService.UpdateStatus(success ? $"{displayName} instalado com sucesso!" : $"Erro ao instalar {displayName}");
            return success;
        }

        public static readonly string[][] SoftwareList = new string[][]
        {
            new[] { "Google.Chrome", "Google Chrome" },
            new[] { "Mozilla.Firefox", "Mozilla Firefox" },
            new[] { "7zip.7zip", "7-Zip" },
            new[] { "VideoLAN.VLC", "VLC Media Player" },
            new[] { "AnyDeskSoftwareGmbH.AnyDesk", "AnyDesk" },
            new[] { "TeamViewer.TeamViewer", "TeamViewer" },
            new[] { "Microsoft.Office", "Microsoft Office" },
            new[] { "Adobe.Acrobat.Reader.64bit", "Adobe Reader" }
        };
    }
}
