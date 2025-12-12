namespace AutomationAPI.DTOs
{
    public class AutomationResultDto
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public bool Success { get; set; }
        public double ConfidenceScore { get; set; }
        public string ProcessedOutput { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
        public List<string> Errors { get; set; } = new();
        public Dictionary<string, object> Metadata { get; set; } = new();

        public AutomationResultDto()
        {
            ProcessedAt = DateTime.UtcNow;
        }
    }
}
