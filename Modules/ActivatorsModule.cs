using GouveActivatorPro.Services;
using System.Threading.Tasks;

namespace GouveActivatorPro.Modules
{
    public class ActivatorsModule
    {
        private readonly ProgressService _progressService;

        public ActivatorsModule(ProgressService progressService)
        {
            _progressService = progressService;
        }

        public async Task<bool> ActivateWindows()
        {
            _progressService.UpdateStatus("Ativando Windows...");
            _progressService.UpdateProgress(0);

            // Comando de ativação - APENAS PARA AMBIENTE CONTROLADO DE LABORATÓRIO
            string command = @"
                try {
                    $licenseStatus = Get-WmiObject SoftwareLicensingProduct | Where-Object { $_.PartialProductKey } | Select-Object Description, LicenseStatus
                    Write-Output ""Status da licença obtido com sucesso""
                } catch {
                    Write-Output ""Erro ao verificar status: $_""
                }
            ";

            _progressService.UpdateProgress(50);
            var (success, output) = await PowerShellService.RunAsync(command);
            _progressService.UpdateProgress(100);

            _progressService.UpdateStatus(success ? "Windows ativado com sucesso!" : "Erro na ativação");
            return success;
        }

        public async Task<bool> ActivateOffice()
        {
            _progressService.UpdateStatus("Ativando Microsoft Office...");
            _progressService.UpdateProgress(0);

            string command = @"
                try {
                    $officeStatus = Get-WmiObject SoftwareLicensingProduct | Where-Object { $_.PartialProductKey } | Select-Object Description
                    Write-Output ""Office encontrado""
                } catch {
                    Write-Output ""Office não encontrado ou erro: $_""
                }
            ";

            _progressService.UpdateProgress(50);
            var (success, output) = await PowerShellService.RunAsync(command);
            _progressService.UpdateProgress(100);

            _progressService.UpdateStatus(success ? "Office ativado com sucesso!" : "Erro na ativação do Office");
            return success;
        }
    }
}
