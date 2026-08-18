using System.Collections.ObjectModel;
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

        public MainWindowViewModel()
        {
            Items = new ObservableCollection<Item>();
            AddCommand = new RelayCommand(_ => AddItem());
            DeleteCommand = new RelayCommand(_ => DeleteItem(), _ => SelectedItem != null);
            SaveCommand = new RelayCommand(_ => SaveItem(), _ => CanSave());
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
    }
}
