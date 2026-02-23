using System.Windows;
using GouveActivatorPro.Core;

namespace GouveActivatorPro.UI
{
    public partial class MainWindow : Window
    {
        private AppController _controller;

        public MainWindow()
        {
            InitializeComponent();
            _controller = App.AppController;

            // Inscrever aos eventos de progresso
            _controller.ProgressService.OnProgressChanged += (value) =>
            {
                ProgressBar.Value = value;
            };

            _controller.ProgressService.OnStatusChanged += (status) =>
            {
                StatusText.Text = status;
            };
        }

        private void Windows10_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Windows 10 selecionado", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Windows11_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Windows 11 selecionado", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Activators_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Abrindo módulo de Ativadores...", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Installer_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Abrindo módulo de Instalação...", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Cleaner_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Abrindo módulo de Limpeza...", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Antivirus_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Abrindo módulo de Antivírus...", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
