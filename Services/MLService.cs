// using Microsoft.ML;
// using Microsoft.ML.Data;

// namespace AutomationAPI.Services
// {
//     public class MLService : IMLService
//     {
//         private readonly MLContext _mlContext;
//         private ITransformer? _model;
//         private readonly string _modelPath = "automation_model.zip";

//         public class ModelInput
//         {
//             [LoadColumn(0)]
//             public string Description { get; set; } = string.Empty;

//             [LoadColumn(1)]
//             public float AutomationScore { get; set; }
//         }

//         public class ModelOutput
//         {
//             [ColumnName("Score")]
//             public float PredictedScore { get; set; }
//         }

//         public MLService()
//         {
//             _mlContext = new MLContext(seed: 0);
//             LoadModel();
//         }

//         public async Task<double> PredictAutomationPotentialAsync(string taskDescription)
//         {
//             if (_model == null)
//                 return 0.5;

//             return await Task.Run(() =>
//             {
//                 var predictionEngine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(_model);
//                 var input = new ModelInput { Description = taskDescription };
//                 var prediction = predictionEngine.Predict(input);
//                 return Math.Min(1.0, Math.Max(0.0, prediction.PredictedScore));
//             });
//         }

//         public async Task TrainModelAsync(List<TrainingData> trainingData)
//         {
//             await Task.Run(() =>
//             {
//                 var data = trainingData.Select(t => new ModelInput
//                 {
//                     Description = t.Description,
//                     AutomationScore = t.AutomationScore
//                 }).ToList();

//                 var dataView = _mlContext.Data.LoadFromEnumerable(data);

//                 var pipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(ModelInput.Description))
//                     .Append(_mlContext.Regression.Trainers.Sdca(
//                         labelColumnName: nameof(ModelInput.AutomationScore), 
//                         featureColumnName: "Features"));

//                 _model = pipeline.Fit(dataView);
//                 _mlContext.Model.Save(_model, dataView.Schema, _modelPath);
//             });
//         }

//         private void LoadModel()
//         {
//             if (File.Exists(_modelPath))
//             {
//                 _model = _mlContext.Model.Load(_modelPath, out _);
//             }
//         }
//     }
// }

using Microsoft.ML;
using Microsoft.ML.Data;

namespace AutomationAPI.Services
{
    public class MLService : IMLService
    {
        private readonly MLContext _mlContext;
        private ITransformer? _model;
        private readonly string _modelPath = "automation_model.zip";

        public class ModelInput
        {
            [LoadColumn(0)]
            public string Description { get; set; } = string.Empty;

            [LoadColumn(1)]
            public float AutomationScore { get; set; }
        }

        public class ModelOutput
        {
            [ColumnName("Score")]
            public float PredictedScore { get; set; }
        }

        public MLService()
        {
            _mlContext = new MLContext(seed: 0);
            LoadModel();
        }

        public async Task<double> PredictAutomationPotentialAsync(string taskDescription)
        {
            if (_model == null)
            {
                // Return default score based on keywords if model not trained
                return CalculateDefaultScore(taskDescription);
            }

            return await Task.Run(() =>
            {
                try
                {
                    var predictionEngine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(_model);
                    var input = new ModelInput { Description = taskDescription };
                    var prediction = predictionEngine.Predict(input);
                    return Math.Min(1.0, Math.Max(0.0, prediction.PredictedScore));
                }
                catch
                {
                    return CalculateDefaultScore(taskDescription);
                }
            });
        }

        private double CalculateDefaultScore(string description)
        {
            // Simple keyword-based scoring for demonstration
            var lowerDesc = description.ToLower();
            double score = 0.5; // Base score

            // High automation potential keywords
            if (lowerDesc.Contains("repetitive") || lowerDesc.Contains("batch") || 
                lowerDesc.Contains("automated") || lowerDesc.Contains("scheduled"))
                score += 0.2;

            if (lowerDesc.Contains("manual") || lowerDesc.Contains("excel") || 
                lowerDesc.Contains("data entry"))
                score += 0.15;

            if (lowerDesc.Contains("report") || lowerDesc.Contains("email") || 
                lowerDesc.Contains("notification"))
                score += 0.1;

            // Low automation potential keywords
            if (lowerDesc.Contains("creative") || lowerDesc.Contains("decision") || 
                lowerDesc.Contains("analysis"))
                score -= 0.15;

            return Math.Min(1.0, Math.Max(0.0, score));
        }

        public async Task TrainModelAsync(List<TrainingData> trainingData)
        {
            await Task.Run(() =>
            {
                try
                {
                    var data = trainingData.Select(t => new ModelInput
                    {
                        Description = t.Description,
                        AutomationScore = t.AutomationScore
                    }).ToList();

                    var dataView = _mlContext.Data.LoadFromEnumerable(data);

                    var pipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(ModelInput.Description))
                        .Append(_mlContext.Regression.Trainers.Sdca(
                            labelColumnName: nameof(ModelInput.AutomationScore), 
                            featureColumnName: "Features"));

                    _model = pipeline.Fit(dataView);
                    _mlContext.Model.Save(_model, dataView.Schema, _modelPath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Model training failed: {ex.Message}");
                }
            });
        }

        private void LoadModel()
        {
            try
            {
                if (File.Exists(_modelPath))
                {
                    _model = _mlContext.Model.Load(_modelPath, out _);
                    Console.WriteLine("ML Model loaded successfully from " + _modelPath);
                }
                else
                {
                    Console.WriteLine("ML Model not found. Using default scoring. Train a model using POST /api/ML/train endpoint.");
                    _model = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load ML model: {ex.Message}. Using default scoring.");
                _model = null;
            }
        }
    }
}
