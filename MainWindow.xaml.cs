using System.Windows;
using WeaponDPSCalculator.ViewModel;

namespace WeaponDPSCalculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainWindowViewModel vm = new MainWindowViewModel();
            DataContext = vm;
        }

        private void ColumnDefinition_Scroll(object sender, System.Windows.Controls.Primitives.ScrollEventArgs e)
        {

        }

        private void SearchBar_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}