using System;

namespace GouveActivatorPro.Services
{
    public class ProgressService
    {
        public event Action<int> OnProgressChanged;
        public event Action<string> OnStatusChanged;

        private int _currentProgress = 0;

        public int CurrentProgress
        {
            get => _currentProgress;
            set
            {
                _currentProgress = Math.Max(0, Math.Min(100, value));
                OnProgressChanged?.Invoke(_currentProgress);
            }
        }

        public void UpdateProgress(int value)
        {
            CurrentProgress = value;
        }

        public void UpdateStatus(string status)
        {
            OnStatusChanged?.Invoke(status);
        }

        public void Reset()
        {
            CurrentProgress = 0;
            OnStatusChanged?.Invoke("Aguardando ação...");
        }
    }
}
