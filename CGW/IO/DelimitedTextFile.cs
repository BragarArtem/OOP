using System.ComponentModel;
using System.Text;

namespace CGW;
static class DelimitedTextFile
{
    static DelimitedTextFile()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }
    private const char separator = '\t';
    public static string[] SplitLine(string line)
    {
        string[] parts = line.Split(separator);
        return parts;
    }
    public static LoadResult ReadTableFile(string path)
    {
        string[] lines = ReadAllLinesAutoEncoding(path);
        if(lines.Length == 0)
        {
            throw new InvalidDataException("Файл порожній");
        }
        string[] headers = SplitLine(lines[0]);
        List<string[]> rows = new List<string[]>();
        List<int> skippedLines = new List<int>();
        for(int i = 1; i < lines.Length; i++)
        {
           string[] parts = SplitLine(lines[i]);
           if(parts.Length > headers.Length)
            {
                skippedLines.Add(i+1);
                continue;
            }
            if(parts.Length < headers.Length)
            {
                parts = ExpandCells(parts, headers.Length);
            }
            parts = AddStartCell(parts, (rows.Count + 1).ToString());
            rows.Add(parts);
        }
        headers = AddStartCell(headers, TableModel.NumberColumnName);
        TableModel table = new TableModel(headers, rows);
        LoadResult result = new LoadResult(table, skippedLines);
        return result;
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
    private static string[] AddStartCell(string[] parts, string firstCell)
    {
        string[] result = new string[parts.Length + 1];
        for(int i = 0; i < result.Length; i++)
        {
            if(i == 0)
            {
                result[0] = firstCell;
            }
            else
            {
                result[i] = parts[i-1];
            }
        }
        return result;
    }
    public static void WriteTableFile(TableModel table, string path)
    {
        StringBuilder sb = new StringBuilder();
        string[] headers = table.ColumnNames;
        string Headerline = string.Join(separator, headers, 1, headers.Length - 1);
        sb.AppendLine(Headerline);
        foreach(string[] row in table.Rows)
        {
            string rowText = string.Join(separator, row, 1, row.Length - 1);
            sb.AppendLine(rowText);
        }
        File.WriteAllText(path, sb.ToString());
    } 
    private static string ReadAllTextAutoEncoding(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        UTF8Encoding encoding = new UTF8Encoding(false, true);
        try
        {
            return encoding.GetString(bytes);    
        } 
        catch(DecoderFallbackException)
        {
           return Encoding.GetEncoding(1251).GetString(bytes);
        }
    }
    private static string[] ReadAllLinesAutoEncoding(string path)
    {
        string text = ReadAllTextAutoEncoding(path);
        text = text.TrimStart('\uFEFF');
        text = text.ReplaceLineEndings("\n");
        text = text.TrimEnd('\n');
        if(string.IsNullOrEmpty(text))
        {
            return new string[0]; 
        }
        return text.Split('\n');
    }
}