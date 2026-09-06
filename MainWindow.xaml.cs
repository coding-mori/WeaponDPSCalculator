using System.Windows;
using System.Windows.Input;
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

        private void Btn_AddClick(object sender, RoutedEventArgs e)
        {
            Application.Current.Dispatcher.BeginInvoke(new System.Action(() =>
            {
                txtWeaponName.Focus();
                txtWeaponName.SelectAll();
            }), System.Windows.Threading.DispatcherPriority.ContextIdle);
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DataContext is ViewModel.MainWindowViewModel vm && vm.HasUnsavedChanges)
            {
                var result = MessageBox.Show(
                    "Do you want to close without saving?",
                    "There are unsaved changes.",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}