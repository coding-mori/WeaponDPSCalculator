using System.Windows;
using System.Windows.Controls;

namespace WeaponDPSCalculator.View.UserControls
{
    public partial class SearchBar : UserControl
    {
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(
                "Text",
                typeof(string),
                typeof(SearchBar),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public SearchBar()
        {
            InitializeComponent();
            btnClear.Visibility = Visibility.Hidden;
        }

        private void btnclear_Click(object sender, RoutedEventArgs e)
        {
            Text = string.Empty;
            txtInput.Focus();
        }

        private void txtInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtInput.Text))
            {
                tbPlaceholder.Visibility = Visibility.Visible;
                btnClear.Visibility = Visibility.Hidden;
            }
            else
            {
                tbPlaceholder.Visibility = Visibility.Hidden;
                btnClear.Visibility = Visibility.Visible;
            }
        }
    }
}