using Microsoft.Extensions.Configuration;
using SmsTest2.Model;
using SmsTest2.ViewModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Input;

namespace SmsTest2
{
    public class MainViewModel
    {
        //reg delete HKCU\Environment /v VARIABLE_NAME /f
        //^ Cmd удалит ненужную переменную, может потребоваться перезапуск
        public ObservableCollection<EnvironmentVariableViewModel> EnvironmentVariables { get; set; } = [];

        public ICommand AddVariableCommand { get; set; }

        private readonly static EnvironmentVariable _defaultVariable = new("NEW", "", "");
        public MainViewModel()
        {
            Trace.AutoFlush = true;
            Trace.Listeners.Clear();
            string logFileName = $"test-sms-console-app-{DateTime.UtcNow:yyyyMMdd}.log";
            Trace.Listeners.Add(new TextWriterTraceListener(logFileName));

            AddVariableCommand = new Command(AddVariable);

            var envVariables = GetEnvVariables();
            foreach (var variable in envVariables)
            {
                AddOrGetVariable(variable);
            }
        }

        private void AddVariable()
        {
            AddVariable(_defaultVariable);
        }

        private void AddVariable(EnvironmentVariable environmentVariable)
        {
            var allEnvs = Environment.GetEnvironmentVariables(EnvironmentVariableTarget.User);

            if (allEnvs.Contains(environmentVariable.Name))
            {
                environmentVariable.Name = $"{environmentVariable.Name}(1)";
            }

            SetVariableInEnvironment(environmentVariable);
        }

        private void AddOrGetVariable(EnvironmentVariable environmentVariable)
        {
            var allEnvs = Environment.GetEnvironmentVariables(EnvironmentVariableTarget.User);

            if (allEnvs.Contains(environmentVariable.Name))
            {
                var value = (string?)allEnvs[environmentVariable.Name];

                environmentVariable.Value = value is null ? string.Empty : value;
            }

            SetVariableInEnvironment(environmentVariable);
        }

        private void SetVariableInEnvironment(EnvironmentVariable environmentVariable)
        {
            if (EnvironmentVariables.Count > 0)
            {
                EnvironmentVariables[^1].IsLast = false;
            }

            SetVariableInEnvironment(environmentVariable.Name, environmentVariable.Value);

            EnvironmentVariableViewModel variable = new(environmentVariable) { IsLast = true };

            EnvironmentVariables.Add(variable);
            Trace.WriteLine("Была добавлена новая переменная");

            variable.PropertyChanged += Variable_PropertyChanged;
        }

        private void SetVariableInEnvironment(string variable, string value)
        {
            Environment.SetEnvironmentVariable(variable, value, EnvironmentVariableTarget.User);
        }

        private void Variable_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (sender is EnvironmentVariableViewModel variableViewModel)
            {
                if (e.PropertyName == "IsLast")
                {
                    return;
                }

                SetVariableInEnvironment(variableViewModel.Name, variableViewModel.Value);

                StringBuilder stringBuilder = new();

                stringBuilder.Append($"Была изменена переменная {variableViewModel.Name}, свойство {e.PropertyName}");


                if (e is PropertyChangedEventWithValuesArgs args)
                {
                    stringBuilder.Append($": старое значение {args.OldValue}, новое значение {args.NewValue}");
                }

                stringBuilder.AppendLine();
                Trace.WriteLine(stringBuilder);
            }
        }

        private static List<EnvironmentVariable> GetEnvVariables()
        {
            var conf = GetConfig();
            List<string> names = [.. conf.GetSection("Settings:EnvVariables")
                                       .GetChildren()
                                       .Select(x => x.Value)];

            List<EnvironmentVariable> variables = new(names.Count);

            foreach (string name in names)
            {
                variables.Add(new(name, string.Empty, string.Empty));
            }

            return variables;
        }

        private static IConfigurationRoot GetConfig()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            return configuration;
        }

       
    }
}
