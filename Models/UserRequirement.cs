namespace AutomationAPI.Models
{
    public class UserRequirement
    {
        public int Id { get; set; }
        public string RequirementType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string LogicDefinition { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool IsProcessed { get; set; }
    }
}
