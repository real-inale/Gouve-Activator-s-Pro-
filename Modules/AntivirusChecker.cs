using GouveActivatorPro.Services;
using System.Threading.Tasks;

namespace GouveActivatorPro.Modules
{
    public class AntivirusChecker
    {
        private readonly ProgressService _progressService;

        public AntivirusChecker(ProgressService progressService)
        {
            _progressService = progressService;
        }

        public async Task<(bool success, string status)> CheckStatusAsync()
        {
            _progressService.UpdateStatus("Verificando status do Windows Defender...");
            _progressService.UpdateProgress(0);

            string command = @"
                try {
                    $defenderStatus = Get-MpComputerStatus -ErrorAction SilentlyContinue
                    if ($defenderStatus) {
                        $realtimeProtection = $defenderStatus.RealTimeProtectionEnabled
                        $signatureStatus = $defenderStatus.AntivirusSignatureLastUpdated
                        Write-Output ""Proteção em Tempo Real: $realtimeProtection""
                        Write-Output ""Última Atualização: $signatureStatus""
                    } else {
                        Write-Output ""Windows Defender não disponível""
                    }
                } catch {
                    Write-Output ""Erro ao verificar Defender: $_""
                }
            ";

            _progressService.UpdateProgress(50);
            var (success, output) = await PowerShellService.RunAsync(command);
            _progressService.UpdateProgress(100);

            _progressService.UpdateStatus("Verificação concluída!");
            return (success, output);
        }

        public async Task<bool> UpdateDefinitionsAsync()
        {
            _progressService.UpdateStatus("Atualizando definições do Antivírus...");
            _progressService.UpdateProgress(0);

            string command = @"
                try {
                    Update-MpSignature -ErrorAction SilentlyContinue
                    Write-Output ""Definições atualizadas com sucesso""
                } catch {
                    Write-Output ""Erro ao atualizar: $_""
                }
            ";

            _progressService.UpdateProgress(50);
            var (success, output) = await PowerShellService.RunAsync(command);
            _progressService.UpdateProgress(100);

            _progressService.UpdateStatus(success ? "Definições atualizadas!" : "Erro na atualização");
            return success;
        }
    }
}
