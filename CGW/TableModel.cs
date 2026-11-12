namespace CGW;
public class TableModel
{
    public List<string[]> Rows {get;}
    public string[] ColumnNames {get;}
    public int ColumnsCount {
        get
        {
            return ColumnNames.Length;
        }
    }
    public int RowsCount
    {
        get
        {
            return Rows.Count;
        }
    }
    public TableModel(string[] columnNames, List<string[]> rows)
    {
        Rows = rows;
        ColumnNames = columnNames;
    }
}