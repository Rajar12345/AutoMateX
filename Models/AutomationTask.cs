namespace AutomationAPI.Models
{
    public class AutomationTask
    {
        public int Id { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string TaskType { get; set; } = string.Empty;
        public string InputData { get; set; } = string.Empty;
        public string OutputData { get; set; } = string.Empty;
        public bool IsAutomated { get; set; }
        public double ConfidenceScore { get; set; }
    }
}
