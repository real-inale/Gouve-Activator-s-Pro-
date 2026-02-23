using System.Windows;
using System.Windows.Controls;

namespace GouveActivatorPro.UI.Pages
{
    public partial class Cleaner : Page
    {
        public Cleaner()
        {
            InitializeComponent();
        }

        private async void CleanTemp_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            await controller.Cleaner.CleanTempAsync();
        }

        private async void CleanPrefetch_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            await controller.Cleaner.CleanPrefetchAsync();
        }

        private async void CleanCache_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            await controller.Cleaner.CleanCacheAsync();
        }

        private async void EmptyRecyclebin_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            await controller.Cleaner.EmptyRecyclebinAsync();
        }

        private async void CleanAll_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            await controller.Cleaner.CleanTempAsync();
            await controller.Cleaner.CleanPrefetchAsync();
            await controller.Cleaner.CleanCacheAsync();
            await controller.Cleaner.EmptyRecyclebinAsync();
            MessageBox.Show("Limpeza completa finalizada!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
