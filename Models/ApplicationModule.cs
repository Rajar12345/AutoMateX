namespace AutomationAPI.Models
{
    public class ApplicationModule
    {
        public int Id { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string ModuleType { get; set; } = string.Empty;
        public string DataFlowInput { get; set; } = string.Empty;
        public string DataFlowOutput { get; set; } = string.Empty;
        public string Configuration { get; set; } = string.Empty;
    }
}
