namespace SmsTest2.Model
{
    public class EnvironmentVariable(string name, string value, string comment)
    {
        public string Name { get; set; } = name;
        public string Value { get; set; } = value;
        public string Comment { get; set; } = comment;
    }
}
