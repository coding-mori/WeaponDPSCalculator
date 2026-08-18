using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WeaponDPSCalculator.MVVM
{
    internal class ViewModelBase : INotifyPropertyChanged
    {


        public event PropertyChangedEventHandler PropertyChanged;

        protected void onpropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
