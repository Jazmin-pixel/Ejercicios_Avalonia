using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ClinicaElCanton
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new ViewModels.MainWindowViewModel();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
