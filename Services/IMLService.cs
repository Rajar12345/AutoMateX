namespace AutomationAPI.Services
{
    public interface IMLService
    {
        Task<double> PredictAutomationPotentialAsync(string taskDescription);
        Task TrainModelAsync(List<TrainingData> trainingData);
    }

    public class TrainingData
    {
        public string Description { get; set; } = string.Empty;
        public float AutomationScore { get; set; }
    }
}
