using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutoRebarNumber.Model
{
    public class MappingItem : INotifyPropertyChanged
    {
        private string _currentValue;
        private string _newValue;
        private bool _enableSwap;

        public string CurrentValue
        {
            get { return _currentValue; }
            set { _currentValue = value; OnPropertyChanged(); }
        }

        public string NewValue
        {
            get { return _newValue; }
            set { _newValue = value; OnPropertyChanged(); }
        }

        public bool EnableSwap
        {
            get { return _enableSwap; }
            set { _enableSwap = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
