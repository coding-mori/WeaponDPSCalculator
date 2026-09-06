using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows.Data;
using System.Windows.Input;
using WeaponDPSCalculator.Model;
using WeaponDPSCalculator.MVVM;

namespace WeaponDPSCalculator.ViewModel
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private string? currentFilePath = null;
        public ObservableCollection<Item> Items { get; }
        public RelayCommand SelectImageCommand { get; }
        public RelayCommand NewCommand { get; }
        public RelayCommand OpenCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand SaveAsCommand { get; }
        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }
        private string searchText = string.Empty;
        public bool HasUnsavedChanges { get; set; } = false;
        

        public MainWindowViewModel()
        {
            Items = new ObservableCollection<Item>();

            NewCommand = new RelayCommand(_ => CreateNewFile());
            OpenCommand = new RelayCommand(_ => OpenFile());
            SaveCommand = new RelayCommand(_ => SaveFile(), _ => Items.Count > 0);
            SaveAsCommand = new RelayCommand(_ => SaveFileAs(), _ => Items.Count > 0);
            AddCommand = new RelayCommand(_ => AddItem());
            DeleteCommand = new RelayCommand(_ => DeleteItem(), _ => SelectedItem != null);
            SelectImageCommand = new RelayCommand(_ => SelectImage(), _ => SelectedItem != null);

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

        private void CreateNewFile()
        {
            Items.Clear();
            currentFilePath = null;
            AddItem();
        }

        private void OpenFile()
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    currentFilePath = openDialog.FileName;

                    string jsonString = File.ReadAllText(currentFilePath);

                    var loadedItems = JsonSerializer.Deserialize<List<Item>>(jsonString);

                    if (loadedItems != null)
                    {
                        Items.Clear();

                        foreach (var item in loadedItems)
                        {
                            Items.Add(item);
                        }

                        SelectedItem = Items[0];
                    }
                    HasUnsavedChanges = false;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error opening file: {ex.Message}");
                }
            }
        }

        private void SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileAs();
                return;
            }

            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };

                string jsonString = JsonSerializer.Serialize(Items, options);

                File.WriteAllText(currentFilePath, jsonString);
                HasUnsavedChanges = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving file: {ex.Message}");
            }
        }

        private void SaveFileAs()
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                DefaultExt = "json"
            };
         
            if (saveDialog.ShowDialog() == true)
            {
                currentFilePath = saveDialog.FileName;
                SaveFile();
                HasUnsavedChanges = false;
            }
        }

        private void AddItem()
        {
            var newItem = new Item
            {
                Name = "New Weapon",
                AttackDamage = 10,
                AttackSpeed = 10
            }; ;
            Items.Add(newItem);
            SelectedItem = newItem;

            HasUnsavedChanges = true;
        }

        private void DeleteItem()
        {
            if (SelectedItem != null) Items.Remove(SelectedItem);
            HasUnsavedChanges = true;
        }

        private void SelectImage()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tiff;*.ico|All Files (*.*)|*.*"};
            if (dialog.ShowDialog() == true && SelectedItem != null)
            {
                SelectedItem.ImagePath = dialog.FileName;
                HasUnsavedChanges = true;
            }
        }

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
