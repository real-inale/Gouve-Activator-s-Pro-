using System.Windows;
using System.Windows.Controls;

namespace GouveActivatorPro.UI.Pages
{
    public partial class Installer : Page
    {
        public Installer()
        {
            InitializeComponent();
            LoadApplicationsList();
        }

        private void LoadApplicationsList()
        {
            var softwareList = GouveActivatorPro.Modules.SoftwareInstaller.SoftwareList;

            foreach (var app in softwareList)
            {
                var checkbox = new CheckBox
                {
                    Content = app[1],
                    Foreground = System.Windows.Media.Brushes.White,
                    FontSize = 12,
                    Padding = new Thickness(10)
                };

                AppsPanel.Children.Add(checkbox);
            }
        }

        private void InstallSelected_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Iniciando instalação dos aplicativos selecionados...", "Info");
        }
    }
}
