
namespace CGW;
public class TableLayout
{
    public const int HeaderRow = -1;
    public const int CellGap = 3;
    private const int MinWidth = 30;
    private const int MaxWidth = 300;
    private int[] _columnWidths = new int[0];
    private int _rowsCount;
    private Font _font = Control.DefaultFont;
    public int RowHeight
    {
        get
        {
            return _font.Height + 2*CellGap;
        }
    }
    public int HeaderHeight
    {
        get
        {
            return RowHeight;
        }
    }
    public Size ContentSize {get; private set;}
    public void Recalculate(TableModel? table, Font font)
    {
        _font = font;
        if(table == null)
        {
            _columnWidths = new int[0];
            _rowsCount = 0;
            ContentSize = new Size(0,0);
            return;
        }

        _rowsCount = table.RowsCount;
        _columnWidths = new int[table.ColumnsCount];
        for(int i = 0; i < _columnWidths.Length; i++)
        {
            _columnWidths[i] = CalculateColumnSize(i, table);
        }
        int totalWidth = 0;
        foreach(int cellWidth in _columnWidths)
        {
            totalWidth += cellWidth;
        }
        int totalHeight = HeaderHeight + (RowHeight * table.RowsCount);
        ContentSize = new Size(totalWidth, totalHeight);
    }
    public Rectangle GetCellBorders(int row, int column, Point scrollOfset)
    {
        int x = scrollOfset.X;
        for(int i = 0; i < column; i++)
        {
            x += _columnWidths[i];
        }
        bool isHeader = row == HeaderRow;
        int y = isHeader ? 0 : HeaderHeight + row * RowHeight + scrollOfset.Y;
        int height = isHeader ? HeaderHeight : RowHeight;
        return new Rectangle(x, y, _columnWidths[column], height);
    }
    public int FindColumnAt(int x, Point scrollOffset)
    {
        int columnLeft = scrollOffset.X;
        for(int i = 0; i < _columnWidths.Length; i++)
        {
            int columnRight = columnLeft + _columnWidths[i];
            if(x < columnRight)
            {
                return i;
            }
            columnLeft = columnRight;
        }
        return -1;
    }
    public int FindRowAt(int y, Point scrollOffset)
    {
        int contentY = y - scrollOffset.Y - HeaderHeight;
        if(contentY < 0)
        {
            return -1;
        }
        int row = contentY / RowHeight;
        if(row >= _rowsCount)
        {
            return -1;
        }
        return row;
    }
    private int CalculateColumnSize(int columnIndex, TableModel table)
    {
        int headerWidth = TextRenderer.MeasureText(table.ColumnNames[columnIndex], _font).Width + 6;
        int longest = headerWidth;
        for(int i = 0; i < table.RowsCount; i++)
        {
            int columnsCellWidth = TextRenderer.MeasureText(table.Rows[i][columnIndex], _font).Width;
            if(longest < columnsCellWidth)
            {
                longest = columnsCellWidth;
            }
        }
        longest = longest + 2*CellGap;
        return  Math.Clamp(longest, MinWidth, MaxWidth);
    }
}