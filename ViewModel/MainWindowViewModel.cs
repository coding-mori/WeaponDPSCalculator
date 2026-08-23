using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using WeaponDPSCalculator.Model;
using WeaponDPSCalculator.MVVM;

namespace WeaponDPSCalculator.ViewModel
{
    internal class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<Item> Items { get; }
        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand SaveCommand { get; }
        private string searchText = string.Empty;

        public MainWindowViewModel()
        {
            Items = new ObservableCollection<Item>();
            Items.Add(new Item { Name = "Sword", ImagePath = @"C:\Users\ethan\Documents\wpf\WeaponStatsCalculator\Images\sword.jpg", AttackDamage = 15, AttackSpeed = 1 });
            Items.Add(new Item { Name = "Axe", AttackDamage = 25, AttackSpeed = 0.5 });
            Items.Add(new Item { Name = "Bow", AttackDamage = 20, AttackSpeed = 0.7 });
            Items.Add(new Item { Name = "Dagger", AttackDamage = 7, AttackSpeed = 1.5 });

            AddCommand = new RelayCommand(_ => AddItem());
            DeleteCommand = new RelayCommand(_ => DeleteItem(), _ => SelectedItem != null);
            SaveCommand = new RelayCommand(_ => SaveItem(), _ => CanSave());
            ICollectionView view = CollectionViewSource.GetDefaultView(Items);
            view.Filter = FilterWeapons;
        }

        private Item? selectedItem;
        public Item? SelectedItem
        {
            get => selectedItem;
            set
            {
                selectedItem = value;
                onpropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private void AddItem()
        {
            Items.Add(new Item
            {
                Name = "New Weapon",
                AttackDamage = 10,
                AttackSpeed = 1
            });
        }

        private void DeleteItem()
        {
            if (SelectedItem != null) Items.Remove(SelectedItem);
        }

        private void SaveItem()
        {
            // placeholder
        }

        private bool CanSave() => SelectedItem != null;

        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                onpropertyChanged();

                CollectionViewSource.GetDefaultView(Items).Refresh();
            }
        }

        private bool FilterWeapons(object item)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return true;

            if (item is Item weapon)
            {
                return weapon.Name.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }
    }
}
