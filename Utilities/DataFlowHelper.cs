using System.Text.Json;

namespace AutomationAPI.Utilities
{
    public static class DataFlowHelper
    {
        public static Dictionary<string, object> ParseDataFlow(string jsonData)
        {
            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, object>>(jsonData) 
                       ?? new Dictionary<string, object>();
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }

        public static string SerializeDataFlow(Dictionary<string, object> data)
        {
            return JsonSerializer.Serialize(data, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
        }

        public static bool ValidateDataFlow(string inputData, string outputData)
        {
            var input = ParseDataFlow(inputData);
            var output = ParseDataFlow(outputData);
            
            return input.Count > 0 && output.Count > 0;
        }

        public static List<string> GetDataFlowPath(List<string> moduleIds, Dictionary<string, string> connections)
        {
            var path = new List<string>();
            
            foreach (var moduleId in moduleIds)
            {
                if (connections.ContainsKey(moduleId))
                {
                    path.Add($"{moduleId} -> {connections[moduleId]}");
                }
            }
            
            return path;
        }

        public static Dictionary<string, object> MergeDataFlows(params Dictionary<string, object>[] dataFlows)
        {
            var merged = new Dictionary<string, object>();
            
            foreach (var dataFlow in dataFlows)
            {
                foreach (var kvp in dataFlow)
                {
                    merged[kvp.Key] = kvp.Value;
                }
            }
            
            return merged;
        }

        public static bool CheckDataCompatibility(string sourceOutput, string targetInput)
        {
            var source = ParseDataFlow(sourceOutput);
            var target = ParseDataFlow(targetInput);
            
            foreach (var key in target.Keys)
            {
                if (!source.ContainsKey(key))
                {
                    return false;
                }
            }
            
            return true;
        }
    }
}
