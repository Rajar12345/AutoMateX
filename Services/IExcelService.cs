namespace AutomationAPI.Services
{
    public interface IExcelService
    {
        Task<List<Dictionary<string, object>>> ReadExcelFileAsync(string filePath);
        Task WriteExcelFileAsync(string filePath, List<Dictionary<string, object>> data);
    }
}
