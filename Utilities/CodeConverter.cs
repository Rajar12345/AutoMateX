namespace AutomationAPI.Utilities
{
    public static class CodeConverter
    {
        public static string ConvertVBToCSharp(string vbCode)
        {
            var csharpCode = vbCode
                .Replace("Dim ", "var ")
                .Replace("As String", "")
                .Replace("Sub ", "void ")
                .Replace("End Sub", "}")
                .Replace("Function ", "")
                .Replace("End Function", "}");
            
            return csharpCode;
        }

        public static string OptimizeCode(string code)
        {
            return code.Trim();
        }
    }
}
