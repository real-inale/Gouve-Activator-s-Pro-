using System.Windows;
using System.Windows.Controls;

namespace GouveActivatorPro.UI.Pages
{
    public partial class Activators : Page
    {
        public Activators()
        {
            InitializeComponent();
        }

        private async void ActivateWindows_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            await controller.Activators.ActivateWindows();
        }

        private async void ActivateOffice_Click(object sender, RoutedEventArgs e)
        {
            var controller = App.AppController;
            await controller.Activators.ActivateOffice();
        }
    }
}
