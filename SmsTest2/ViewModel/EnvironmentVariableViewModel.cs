using SmsTest2.Model;

namespace SmsTest2.ViewModel
{
    public class EnvironmentVariableViewModel: NotifyPropertyChangedBase
    {
        public string Name
        {
            get => _environmentVariable.Name;
            set
            {
                if (_environmentVariable.Name != value)
                {
                    var oldValue = _environmentVariable.Name;
                    _environmentVariable.Name = value;
                    OnPropertyChanged(nameof(Name), oldValue, value);
                }
            }
        }
        public string Value
        {
            get => _environmentVariable.Value;
            set
            {
                if (_environmentVariable.Value != value)
                {
                    var oldValue = _environmentVariable.Value;
                    _environmentVariable.Value = value;
                    OnPropertyChanged(nameof(Value), oldValue, value);
                }
            }
        }
        public string Comment
        {
            get => _environmentVariable.Comment;
            set
            {
                if (_environmentVariable.Comment != value)
                {
                    var oldValue = _environmentVariable.Comment;
                    _environmentVariable.Comment = value;
                    OnPropertyChanged(nameof(Comment), oldValue, value);
                }
            }
        }

        public bool IsLast
        {
            get => _isLast;
            set
            {
                if (_isLast != value)
                {
                    _isLast = value;
                    OnPropertyChanged(nameof(IsLast));
                }
            }
        }

        public EnvironmentVariableViewModel(EnvironmentVariable environmentVariable)
        {
            _environmentVariable = environmentVariable;
        }

        private EnvironmentVariable _environmentVariable;
        private bool _isLast;
    }
}
