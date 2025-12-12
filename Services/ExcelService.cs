using ClosedXML.Excel;

namespace AutomationAPI.Services
{
    public class ExcelService : IExcelService
    {
        public async Task<List<Dictionary<string, object>>> ReadExcelFileAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                var data = new List<Dictionary<string, object>>();
                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    var firstRow = worksheet.FirstRowUsed();
                    var headers = firstRow.Cells().Select(c => c.Value.ToString()).ToList();

                    foreach (var row in worksheet.RowsUsed().Skip(1))
                    {
                        var rowData = new Dictionary<string, object>();
                        for (int i = 0; i < headers.Count; i++)
                        {
                            rowData[headers[i]] = row.Cell(i + 1).Value;
                        }
                        data.Add(rowData);
                    }
                }
                return data;
            });
        }

        public async Task WriteExcelFileAsync(string filePath, List<Dictionary<string, object>> data)
        {
            await Task.Run(() =>
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    
                    if (data.Any())
                    {
                        var headers = data.First().Keys.ToList();
                        for (int i = 0; i < headers.Count; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = headers[i];
                        }

                        int rowIndex = 2;
                        foreach (var row in data)
                        {
                            for (int i = 0; i < headers.Count; i++)
                            {
                                worksheet.Cell(rowIndex, i + 1).Value = row[headers[i]]?.ToString() ?? "";
                            }
                            rowIndex++;
                        }
                    }
                    workbook.SaveAs(filePath);
                }
            });
        }
    }
}
