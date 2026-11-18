using System.ComponentModel;

namespace CGW;
public class TableViewClass : ScrollableControl
{
    public int RowHeight
    {
        get
        {
            return Font.Height + 2*CellGap;
        }
    }
    public int HeaderHeight
    {
        get
        {
            return RowHeight;
        }
    }
    private int[] _columnWidths = new int[0];
    private const int CellGap = 3;
    private const int MinWidth = 30;
    private const int MaxWidth = 300;
    private TableModel? _table;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TableModel? CurrentTable
    {
        get {return _table;}
        set
        {
            _table = value;
            Recalculate();
            Invalidate();
        }
    }
    public TableViewClass()
    {
        DoubleBuffered = true;
    }
    private void Recalculate()
    {
        if(_table == null)
        {
            _columnWidths = new int[0];
            AutoScrollMinSize = new Size(0,0);
            return;
        }

        _columnWidths = new int[_table.ColumnsCount];
        for(int i = 0; i < _columnWidths.Length; i++)
        {
            _columnWidths[i] = CalculateColumnSize(i, _table);
        }
        int totalWidth = 0;
        foreach(int cellWidth in _columnWidths)
        {
            totalWidth += cellWidth;
        }
        int totalHeight = HeaderHeight + (RowHeight * _table.RowsCount);
        AutoScrollMinSize = new Size(totalWidth, totalHeight);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        DrawCells(e);
        DrawHeader(e);
    }
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        Recalculate();
        Invalidate();
    }
    private void DrawHeader(PaintEventArgs e)
    {
        if(_table == null)
        {
            return;
        }
        Graphics g = e.Graphics;
        int x = 0;
        g.FillRectangle(SystemBrushes.Control, 0, 0, ClientSize.Width, HeaderHeight);
        for(int i = 0; i < _table.ColumnsCount; i++)
        {
            int screenX = x + AutoScrollPosition.X;
            g.DrawRectangle(Pens.Black, screenX, 0, _columnWidths[i], HeaderHeight);
            Rectangle textBox = new Rectangle(screenX + CellGap, CellGap, _columnWidths[i] - 2 * CellGap, HeaderHeight - 2 * CellGap);
            TextRenderer.DrawText(g, _table.ColumnNames[i], Font, textBox, Color.Black, TextFormatFlags.Left|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|TextFormatFlags.EndEllipsis);
            x = x + _columnWidths[i];
        }
    }
    private void DrawCells(PaintEventArgs e)
    {
        if(_table == null)
        {
            return;
        }
        Graphics g = e.Graphics;
        for (int i = 0; i < _table.RowsCount; i++)
        {
            int rowY = HeaderHeight + i * RowHeight + AutoScrollPosition.Y;
            int x = 0;
            for(int j = 0; j < _table.ColumnsCount; j++)
            {
                int columnX = x + AutoScrollPosition.X;
                g.DrawRectangle(Pens.Black, columnX, rowY, _columnWidths[j], RowHeight);
                Rectangle textBox = new Rectangle(columnX + CellGap, rowY + CellGap, _columnWidths[j] - 2 * CellGap, RowHeight - 2 * CellGap);
                TextRenderer.DrawText(g, _table.Rows[i][j], Font, textBox, Color.Black, TextFormatFlags.Left|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|TextFormatFlags.EndEllipsis);
                x = x + _columnWidths[j];
            }
        }
    }
    private int CalculateColumnSize(int columnIndex, TableModel table)
    {
        int headerWidth = TextRenderer.MeasureText(table.ColumnNames[columnIndex], Font).Width;
        int longest = headerWidth;
        for(int i = 0; i < table.RowsCount; i++)
        {
            int columnsCellWidth = TextRenderer.MeasureText(table.Rows[i][columnIndex], Font).Width;
            if(longest < columnsCellWidth)
            {
                longest = columnsCellWidth;
            }
        }
        longest = longest + 2*CellGap;
        return  Math.Clamp(longest, MinWidth, MaxWidth);
    }
    private int FindColumnAt(int x)
    {
        if(_table == null)
        {
            return -1;
        }
        int columnLeft = AutoScrollPosition.X;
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
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if(e.Button != MouseButtons.Right)
        {
            return;
        }
        if(e.Y >= HeaderHeight) {return;}
        int index = FindColumnAt(e.X);
        if(index == -1) {return;}
        MessageBox.Show(index.ToString());
    }
}