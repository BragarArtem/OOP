namespace CGW;
static class DelimitedTextFile
{
    public static string[] SplitLine(string line)
    {
        string[] parts = line.Split('\t');
        return parts;
    }
    public static TableModel ReadTableFile(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] headers = SplitLine(lines[0]);
        List<string[]> rows = new List<string[]>();
        for(int i = 1; i < lines.Length; i++)
        {
           string[] parts = SplitLine(lines[i]);
           if(parts.Length > headers.Length)
            {
                continue;
            }
            if(parts.Length < headers.Length)
            {
                parts = ExpandCells(parts, headers.Length);
            }
            rows.Add(parts);
        }
        TableModel table = new TableModel(headers, rows);
        return table;
    }
    private static string[] ExpandCells(string[] parts, int length)
    {
        string[] result = new string[length];
        for(int i = 0; i < length; i++)
        {
            if (i < parts.Length)
            {
                result[i] = parts[i];
            }
            else
            {
                result[i] = "";
            }
        }
        return result;
    }
    private static string[] AddStartCell(string[] parts, int length)
    {
        string[] result = new string[length];
        for(int i = 0; i < length; i++)
        {
            
        }
        return result;
    }
}