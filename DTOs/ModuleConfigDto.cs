namespace AutomationAPI.DTOs
{
    public class ModuleConfigDto
    {
        public string ModuleName { get; set; } = string.Empty;
        public string ModuleType { get; set; } = string.Empty;
        public Dictionary<string, string> InputParameters { get; set; } = new();
        public Dictionary<string, string> OutputParameters { get; set; } = new();
        public string ConfigurationJson { get; set; } = string.Empty;
    }
}
