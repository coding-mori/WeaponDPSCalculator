using System.Collections.ObjectModel;
using WeaponDPSCalculator.Model;

namespace WeaponDPSCalculator.ViewModel
{
    internal class MainWindowViewModel
    {
        public ObservableCollection<Item> Items { get; set; }
        public MainWindowViewModel()
        {
            // Initialize properties and commands here
        }
        private Item selectedItem;
        public Item SelectedItem
        {
            get { return selectedItem; }
            set { selectedItem = value; }
            }
        }
    }
}
