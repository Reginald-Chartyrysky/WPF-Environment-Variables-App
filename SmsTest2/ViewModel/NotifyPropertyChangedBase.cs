using System.ComponentModel;

namespace SmsTest2.ViewModel
{
    public abstract class NotifyPropertyChangedBase: INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName, string oldValue, string newValue)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventWithValuesArgs(propertyName, oldValue, newValue));
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
