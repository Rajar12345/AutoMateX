using Microsoft.AspNetCore.Mvc;
using AutomationAPI.Services;

namespace AutomationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MLController : ControllerBase
    {
        private readonly IMLService _mlService;
        private readonly ILogger<MLController> _logger;

        public MLController(IMLService mlService, ILogger<MLController> logger)
        {
            _mlService = mlService;
            _logger = logger;
        }

        /// <summary>
        /// Train the ML model with predefined training data
        /// </summary>
        [HttpPost("train")]
        public async Task<ActionResult> TrainModel()
        {
            try
            {
                var trainingData = new List<TrainingData>
                {
                    // High automation potential tasks
                    new TrainingData { Description = "Repetitive data entry from Excel to database", AutomationScore = 0.95f },
                    new TrainingData { Description = "Manual excel report generation daily", AutomationScore = 0.90f },
                    new TrainingData { Description = "Batch file processing automation", AutomationScore = 0.95f },
                    new TrainingData { Description = "Automated email notifications scheduling", AutomationScore = 0.85f },
                    new TrainingData { Description = "Database backup scheduling and monitoring", AutomationScore = 0.90f },
                    new TrainingData { Description = "Automated testing scripts execution", AutomationScore = 0.88f },
                    new TrainingData { Description = "Invoice generation from template", AutomationScore = 0.92f },
                    new TrainingData { Description = "Data migration between systems", AutomationScore = 0.85f },
                    new TrainingData { Description = "Log file analysis and parsing", AutomationScore = 0.87f },
                    new TrainingData { Description = "Scheduled report distribution", AutomationScore = 0.90f },
                    
                    // Medium automation potential tasks
                    new TrainingData { Description = "Customer data validation and cleanup", AutomationScore = 0.70f },
                    new TrainingData { Description = "Semi-automated approval workflow", AutomationScore = 0.65f },
                    new TrainingData { Description = "Basic customer service responses", AutomationScore = 0.60f },
                    new TrainingData { Description = "Inventory tracking updates", AutomationScore = 0.68f },
                    new TrainingData { Description = "Simple data reconciliation", AutomationScore = 0.72f },
                    
                    // Low automation potential tasks
                    new TrainingData { Description = "Creative design and branding work", AutomationScore = 0.15f },
                    new TrainingData { Description = "Strategic business decision making", AutomationScore = 0.10f },
                    new TrainingData { Description = "Complex problem analysis and consulting", AutomationScore = 0.25f },
                    new TrainingData { Description = "Customer relationship management and negotiation", AutomationScore = 0.30f },
                    new TrainingData { Description = "Innovation and research work", AutomationScore = 0.20f },
                    new TrainingData { Description = "Team leadership and mentoring", AutomationScore = 0.12f },
                    new TrainingData { Description = "Custom client presentations", AutomationScore = 0.35f },
                    new TrainingData { Description = "Market research and trend analysis", AutomationScore = 0.40f },
                    new TrainingData { Description = "Product development ideation", AutomationScore = 0.18f },
                    new TrainingData { Description = "Legal review and compliance assessment", AutomationScore = 0.28f }
                };

                _logger.LogInformation("Starting ML model training with {Count} samples", trainingData.Count);

                await _mlService.TrainModelAsync(trainingData);

                _logger.LogInformation("ML model training completed successfully");

                return Ok(new 
                { 
                    success = true,
                    message = "ML model trained successfully",
                    trainingDataCount = trainingData.Count,
                    modelPath = "automation_model.zip",
                    timestamp = DateTime.UtcNow,
                    details = new
                    {
                        highAutomationSamples = trainingData.Count(t => t.AutomationScore >= 0.7f),
                        mediumAutomationSamples = trainingData.Count(t => t.AutomationScore >= 0.5f && t.AutomationScore < 0.7f),
                        lowAutomationSamples = trainingData.Count(t => t.AutomationScore < 0.5f)
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to train ML model");
                return StatusCode(500, new 
                { 
                    success = false,
                    message = "Failed to train ML model",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// Train model with custom training data
        /// </summary>
        [HttpPost("train-custom")]
        public async Task<ActionResult> TrainCustomModel([FromBody] List<TrainingData> trainingData)
        {
            if (trainingData == null || !trainingData.Any())
            {
                return BadRequest(new { message = "Training data cannot be empty" });
            }

            if (trainingData.Any(t => t.AutomationScore < 0 || t.AutomationScore > 1))
            {
                return BadRequest(new { message = "Automation scores must be between 0 and 1" });
            }

            try
            {
                await _mlService.TrainModelAsync(trainingData);

                return Ok(new 
                { 
                    success = true,
                    message = "ML model trained with custom data",
                    trainingDataCount = trainingData.Count,
                    modelPath = "automation_model.zip",
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to train custom ML model");
                return StatusCode(500, new 
                { 
                    success = false,
                    message = "Failed to train ML model",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// Get model information
        /// </summary>
        [HttpGet("model-info")]
        public ActionResult GetModelInfo()
        {
            var modelPath = "automation_model.zip";
            var modelExists = System.IO.File.Exists(modelPath);

            if (modelExists)
            {
                var fileInfo = new FileInfo(modelPath);
                return Ok(new
                {
                    modelExists = true,
                    modelPath = modelPath,
                    fileSize = fileInfo.Length,
                    createdAt = fileInfo.CreationTime,
                    lastModified = fileInfo.LastWriteTime
                });
            }

            return Ok(new
            {
                modelExists = false,
                message = "Model not trained yet. Use POST /api/ML/train to train the model."
            });
        }

        /// <summary>
        /// Test prediction with the trained model
        /// </summary>
        [HttpPost("predict")]
        public async Task<ActionResult> TestPrediction([FromBody] string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return BadRequest(new { message = "Description cannot be empty" });
            }

            try
            {
                var score = await _mlService.PredictAutomationPotentialAsync(description);
                
                return Ok(new
                {
                    description = description,
                    automationScore = Math.Round(score, 2),
                    recommendation = score > 0.7 ? "High automation potential" : 
                                    score > 0.5 ? "Medium automation potential" : 
                                    "Manual process recommended",
                    modelUsed = System.IO.File.Exists("automation_model.zip") ? "Trained ML Model" : "Default Keyword Scoring"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Prediction failed");
                return StatusCode(500, new 
                { 
                    success = false,
                    message = "Prediction failed",
                    error = ex.Message 
                });
            }
        }
    }
}
