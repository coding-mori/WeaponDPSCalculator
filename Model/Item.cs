using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WeaponDPSCalculator.Model
{
    internal class Item : INotifyPropertyChanged
    {
        private string name = string.Empty;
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

        public string DPS => "DPS: " + AttackDamage * AttackSpeed;

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}