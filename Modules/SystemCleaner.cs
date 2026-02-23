using GouveActivatorPro.Services;
using System.Threading.Tasks;

namespace GouveActivatorPro.Modules
{
    public class SystemCleaner
    {
        private readonly ProgressService _progressService;

        public SystemCleaner(ProgressService progressService)
        {
            _progressService = progressService;
        }

        public async Task<bool> CleanTempAsync()
        {
            _progressService.UpdateStatus("Limpando arquivos temporários...");
            _progressService.UpdateProgress(0);

            string command = @"
                try {
                    Remove-Item -Path ""$env:TEMP\*"" -Recurse -Force -ErrorAction SilentlyContinue
                    Remove-Item -Path ""C:\Windows\Temp\*"" -Recurse -Force -ErrorAction SilentlyContinue
                    Write-Output ""Temp limpo com sucesso""
                } catch {
                    Write-Output ""Erro ao limpar temp: $_""
                }
            ";

            _progressService.UpdateProgress(25);
            var (success, output) = await PowerShellService.RunAsync(command);
            _progressService.UpdateProgress(100);

            _progressService.UpdateStatus(success ? "Limpeza concluída!" : "Erro na limpeza");
            return success;
        }

        public async Task<bool> CleanPrefetchAsync()
        {
            _progressService.UpdateStatus("Limpando Prefetch...");
            _progressService.UpdateProgress(0);

            string command = @"
                try {
                    Remove-Item -Path ""C:\Windows\Prefetch\*"" -Recurse -Force -ErrorAction SilentlyContinue
                    Write-Output ""Prefetch limpo com sucesso""
                } catch {
                    Write-Output ""Erro ao limpar prefetch: $_""
                }
            ";

            _progressService.UpdateProgress(50);
            var (success, output) = await PowerShellService.RunAsync(command);
            _progressService.UpdateProgress(100);

            return success;
        }

        public async Task<bool> CleanCacheAsync()
        {
            _progressService.UpdateStatus("Limpando Cache do Windows Update...");
            _progressService.UpdateProgress(0);

            string command = @"
                try {
                    Remove-Item -Path ""C:\Windows\SoftwareDistribution\Download\*"" -Recurse -Force -ErrorAction SilentlyContinue
                    Write-Output ""Cache do Windows Update limpo com sucesso""
                } catch {
                    Write-Output ""Erro ao limpar cache: $_""
                }
            ";

            _progressService.UpdateProgress(50);
            var (success, output) = await PowerShellService.RunAsync(command);
            _progressService.UpdateProgress(100);

            return success;
        }

        public async Task<bool> EmptyRecyclebinAsync()
        {
            _progressService.UpdateStatus("Limpando Lixeira...");
            _progressService.UpdateProgress(0);

            string command = @"
                try {
                    Clear-RecycleBin -Force -ErrorAction SilentlyContinue
                    Write-Output ""Lixeira limpa com sucesso""
                } catch {
                    Write-Output ""Erro ao limpar lixeira: $_""
                }
            ";

            _progressService.UpdateProgress(50);
            var (success, output) = await PowerShellService.RunAsync(command);
            _progressService.UpdateProgress(100);

            return success;
        }
    }
}
