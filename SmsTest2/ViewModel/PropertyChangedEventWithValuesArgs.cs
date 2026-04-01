using System.ComponentModel;

namespace SmsTest2.ViewModel
{
    public class PropertyChangedEventWithValuesArgs(string? propertyName, string oldValue, string newValue) : PropertyChangedEventArgs(propertyName)
    {
        public string OldValue { get; set; } = oldValue;
        public string NewValue { get; set; } = newValue;
    }
}
