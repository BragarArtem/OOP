namespace CGW;
static class DelimitedTextFile
{
    public static string[] SplitLine(string line)
    {
        string[] parts = line.Split('\t');
        return parts;
    }
}