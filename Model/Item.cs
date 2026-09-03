using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WeaponDPSCalculator.Model
{
    internal class Item : INotifyPropertyChanged
    {
        private string name = string.Empty;
        private string imagePath = string.Empty;
        private double attackDamage;
        private double attackSpeed;

        public string Name
        {
            get => name;
            set
            {
                if (name == value) return;
                name = value;
                OnPropertyChanged();
            }
        }

        public string ImagePath
        {
            get => imagePath;
            set
            {
                if (imagePath == value) return;
                imagePath = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ImageSource));
            }
        }

        [JsonIgnore]
        public ImageSource? ImageSource
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImagePath))
                    return null;

                try
                {
                    var uri = new Uri(ImagePath, UriKind.RelativeOrAbsolute);
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = uri;
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    bmp.Freeze();
                    return bmp;
                }
                catch
                {
                    return null;
                }
            }
        }

        public double AttackDamage
        {
            get => attackDamage;
            set
            {
                if (attackDamage == value) return;
                attackDamage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DPS));
            }
        }

        public double AttackSpeed
        {
            get => attackSpeed;
            set
            {
                if (attackSpeed == value) return;
                attackSpeed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DPS));
            }
        }

        [JsonIgnore]
        public string DPS => $"DPS: {AttackDamage * (AttackSpeed / 10)}";

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}