using System.Windows;
using System.Windows.Controls;

namespace GouveActivatorPro.UI.Pages
{
    public partial class Antivirus : Page
    {
        public Antivirus()
        {
            InitializeComponent();
        }

        private async void CheckStatus_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            var (success, status) = await controller.Antivirus.CheckStatusAsync();
            StatusText.Text = status;
        }

        private async void UpdateDefinitions_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            await controller.Antivirus.UpdateDefinitionsAsync();
        }
    }
}
