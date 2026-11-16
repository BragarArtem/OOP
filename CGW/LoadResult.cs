namespace CGW;
public class LoadResult
{
    public TableModel Table {get; }
    public List<int> SkippedLines {get; }
    public LoadResult(TableModel table, List<int> skippedLines)
    {
        Table = table;
        SkippedLines = skippedLines;
    }
}