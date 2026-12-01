namespace CGW;
public enum SortingMethod
{
    Ascend,
    Descend,
    None
}
public class TableModel
{
    public List<string[]> Rows {get; private set;}
    public string[] ColumnNames {get; private set;}
    public bool IsModified {get; private set;}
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

    public SortingMethod Sorting {get; private set;} = SortingMethod.None;
    public int SortedColumnIndex {get; private set;} = -1;
    public const string NumberColumnName = "№";
    public void ResetModified()
    {
        IsModified = false;
    }
    public void MarkModified()
    {
        IsModified = true;
    }
    public TableModel(string[] columnNames, List<string[]> rows)
    {
        Rows = rows;
        ColumnNames = columnNames;
    }
    public void SwitchColumnSort(int columnIndex)
    {
        if(SortedColumnIndex != columnIndex)
        {
            SortedColumnIndex = columnIndex;
            Sorting = SortingMethod.Ascend;
        } else if(Sorting == SortingMethod.Ascend)
        {
            Sorting = SortingMethod.Descend;
        }
        else
        {
            Sorting = SortingMethod.None;
            SortedColumnIndex = -1;
        }
        SortRows();
    }
    private static int CompareRowsNumbers(string[]a, string[] b)
    {
        int numberA = int.Parse(a[0]);
        int numberB = int.Parse(b[0]);
        return numberA.CompareTo(numberB);
    }
    private static int CompareRows(string[] a, string[] b, int column)
    {
        if(column == 0)
        {
            return CompareRowsNumbers(a, b);
        }
        int result = string.Compare(a[column], b[column], StringComparison.CurrentCulture);
        if(result != 0)
        {
            return result;
        }
        return CompareRowsNumbers(a, b);
    }
    private void SortRows()
    {
        if(Sorting == SortingMethod.None)
        {
            Rows.Sort((a, b) => CompareRows(a, b, 0));
        }else if(Sorting == SortingMethod.Ascend)
        {
            Rows.Sort((a, b) => CompareRows(a, b, SortedColumnIndex));
        }
        else
        {
            Rows.Sort((a, b) => CompareRows(b, a, SortedColumnIndex));
        }
    }
    private void ThrowIfColumnNotEditable(int columnIndex)
    {
        if(columnIndex < 0 || columnIndex >= ColumnsCount)
        {
            throw new ArgumentOutOfRangeException(nameof(columnIndex));
        }
        if(columnIndex == 0)
        {
            throw new ArgumentException("Редагування можливе лише по не службовим колонкам", nameof(columnIndex));
        }
    }
    public void SetCell(int rowIndex, int columnIndex, string value)
    {
        if(rowIndex < 0 || rowIndex >= RowsCount)
        {
            throw new ArgumentOutOfRangeException(nameof(rowIndex));
        }
        ThrowIfColumnNotEditable(columnIndex);
        ArgumentNullException.ThrowIfNull(value);
        Rows[rowIndex][columnIndex] = value;
        MarkModified();
        if(Sorting != SortingMethod.None)
        {
            SortRows();
        }
    }
    public void SetHeader(int columnIndex, string value)
    {
        ThrowIfColumnNotEditable(columnIndex);
        ArgumentNullException.ThrowIfNull(value);
        ColumnNames[columnIndex] = value;
        MarkModified();
    }
    public void AddRow()
    {
        string[] newRow = new string[ColumnsCount];
        newRow[0] = (RowsCount + 1).ToString();
        for(int i = 1; i < ColumnsCount; i++)
        {
            newRow[i] = "";
        }
        Rows.Add(newRow);
        MarkModified();
        if(Sorting != SortingMethod.None)
        {
            SortRows();
        }
    }
    public void AddColumn(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        string[] names = ColumnNames;
        Array.Resize(ref names, names.Length + 1);
        names[names.Length - 1] = value;
        ColumnNames = names;
        for(int i = 0; i < Rows.Count; i++)
        {
            string[] row = Rows[i];
            Array.Resize(ref row, row.Length + 1);
            row[row.Length - 1] = "";
            Rows[i] = row;
        }
        MarkModified();
    }
    public void DeleteRow(int rowIndex)
    {
        if(rowIndex < 0 || rowIndex >= RowsCount)
        {
            throw new ArgumentOutOfRangeException(nameof(rowIndex));
        }
        int deletedNumber = int.Parse(Rows[rowIndex][0]);
        Rows.RemoveAt(rowIndex);
        for(int i = 0; i < Rows.Count; i++)
        {
            int number = int.Parse(Rows[i][0]);
            if(number > deletedNumber)
            {
                Rows[i][0] = $"{number - 1}";
            }
        }
        MarkModified();
    }
    public void DeleteColumn(int columnIndex)
    {
        ThrowIfColumnNotEditable(columnIndex);
        if(ColumnsCount <= 2){throw new InvalidOperationException("Досягнуто мінімально допустимого розміру таблиці");}
        ColumnNames = RemoveElement(ColumnNames, columnIndex);
        for(int i = 0; i < Rows.Count; i++)
        {
            Rows[i] = RemoveElement(Rows[i], columnIndex);
        }
        MarkModified();
        SortedColumnIndex = -1;
        Sorting = SortingMethod.None;
        SortRows();
    }
    private static string[] RemoveElement(string[] source, int index)
    {
        string[] result = new string[source.Length - 1];
        Array.Copy(source, 0, result, 0, index);
        Array.Copy(source, index + 1, result, index, source.Length - index - 1);
        return result;
    }
    public static TableModel CreateEmpty()
    {
        string[] columnNames = {NumberColumnName, "Колонка 1"};
        List<string[]> rows = new List<string[]>();
        TableModel table = new TableModel(columnNames, rows);
        table.AddRow();
        table.ResetModified();
        return table;
    }
}