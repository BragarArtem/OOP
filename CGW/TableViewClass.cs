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
    private int _chosenColumn = -1;
    private int _chosenRow = -1;
    private int _editColumn = -1;
    private int _editRow = -1;
    private const int CellGap = 3;
    private const int MinWidth = 30;
    private const int MaxWidth = 300;
    private const int HeaderRow = -1;
    private TableModel? _table;
    private TextBox? _editor;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TableModel? CurrentTable
    {
        get {return _table;}
        set
        {
            _table = value;
            ResetChosenCell();
            Recalculate();
            Invalidate();
        }
    }
    public TableViewClass()
    {
        DoubleBuffered = true;
    }
    private void ResetChosenCell()
    {
        _chosenColumn = -1;
        _chosenRow = -1;
    }
    private void ResetEditCell()
    {
        _editColumn = -1;
        _editRow = -1;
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
    private Rectangle GetCellBorders(int row, int column)
    {
        int x = AutoScrollPosition.X;
        for(int i = 0; i < column; i++)
        {
            x += _columnWidths[i];
        }
        bool isHeader = row == HeaderRow;
        int y = isHeader ? 0 : HeaderHeight + row * RowHeight + AutoScrollPosition.Y;
        int height = isHeader ? HeaderHeight : RowHeight;
        return new Rectangle(x, y, _columnWidths[column], height);
    }
    private void DrawHeader(PaintEventArgs e)
    {
        if(_table == null)
        {
            return;
        }
        Graphics g = e.Graphics;
        g.FillRectangle(SystemBrushes.Control, 0, 0, ClientSize.Width, HeaderHeight);
        for(int i = 0; i < _table.ColumnsCount; i++)
        {
            Rectangle cell = GetCellBorders(HeaderRow, i);
            g.DrawRectangle(Pens.Black, cell);
            Rectangle textBox = new Rectangle(cell.X + CellGap, cell.Y + CellGap, cell.Width - 2 * CellGap, cell.Height - 2 * CellGap);
            TextRenderer.DrawText(g, MakeHeaderText(i, _table), Font, textBox, Color.Black, TextFormatFlags.Left|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|TextFormatFlags.EndEllipsis);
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
            for(int j = 0; j < _table.ColumnsCount; j++)
            {
                Rectangle cell = GetCellBorders(i, j);
                bool isSelected = (i == _chosenRow && (j == _chosenColumn || _chosenColumn == 0));
                if (isSelected)
                {
                    g.FillRectangle(SystemBrushes.Highlight, cell);
                }
                g.DrawRectangle(Pens.Black, cell);
                Rectangle textBox = new Rectangle(cell.X + CellGap, cell.Y + CellGap, cell.Width - 2 * CellGap, cell.Height - 2 * CellGap);
                Color textColor = isSelected ? SystemColors.HighlightText : Color.Black;
                TextRenderer.DrawText(g, _table.Rows[i][j], Font, textBox, textColor, TextFormatFlags.Left|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|TextFormatFlags.EndEllipsis);
            }
        }
    }
    private int CalculateColumnSize(int columnIndex, TableModel table)
    {
        int headerWidth = TextRenderer.MeasureText(table.ColumnNames[columnIndex], Font).Width + 6;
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
        if(_table == null)
        {
            return;
        }
        Focus();
        if(e.Button == MouseButtons.Right)
        {
            if(e.Y >= HeaderHeight) {return;}
            int index = FindColumnAt(e.X);
            if(index == -1) {return;}
            _table.SwitchColumnSort(index);
            ResetChosenCell();
            Invalidate();
        }
        else if(e.Button == MouseButtons.Left)
        {
            SelectCellAt(e.X, e.Y);
        }
    }
    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if(_table == null) {return;}
        int column = FindColumnAt(e.X);
        int row = FindRowAt(e.Y);
        if(e.Y < HeaderHeight)
        {
            if(column == -1){return;}
            BeginEdit(HeaderRow, column, false);
        }
        else
        {
            if(row == -1 || column == -1) {return;}
            BeginEdit(row, column, false);
        }
    }
    protected override void OnScroll(ScrollEventArgs se)
    {
        base.OnScroll(se);
        CancelEdit();
    }
    private string MakeHeaderText(int columnIndex, TableModel table)
    {
        string name = table.ColumnNames[columnIndex];
        if(columnIndex == table.SortedColumnIndex)
        {
            if(table.Sorting == SortingMethod.Ascend)
            {
                return name + " ^";
            }
            else
            {
                return name + " ⌄";
            }
        }
        else
        {
            return name;
        }
    }
    private int FindRowAt(int y)
    {
        if(_table == null)
        {
            return -1;
        }
        int contentY = y - AutoScrollPosition.Y - HeaderHeight;
        if(contentY < 0)
        {
            return -1;
        }
        int row = contentY / RowHeight;
        if(row >= _table.RowsCount)
        {
            return -1;
        }
        return row;
    }
    private void SelectCellAt(int x, int y)
    {
        int row = FindRowAt(y);
        int column = FindColumnAt(x);
        if(row == -1 || column == -1)
        {
            ResetChosenCell();
        }
        _chosenColumn = column;
        _chosenRow = row;
        Invalidate();
    }
    private void BeginEdit(int row, int column, bool isTextCleared)
    {
        if(_table == null || column == 0)
        {
            return;
        }
        if(_editor == null)
        {
            _editor = new TextBox();
            Controls.Add(_editor);
            _editor.KeyDown += Editor_KeyDown;
            _editor.LostFocus += Editor_LostFocus;
        }
        _editor.Bounds = GetCellBorders(row, column);
        if (isTextCleared)
        {
            _editor.Text = "";
        }
        else
        {
            if(row == HeaderRow)
            {
                _editor.Text = _table.ColumnNames[column];
            }
            else
            {
                _editor.Text = _table.Rows[row][column];
            }   
        }
        _editor.Font = Font;
        _editor.Visible = true;
        _editor.Focus();
        _editor.SelectAll();
        _editRow = row;
        _editColumn = column;
    }
    private void CommitEdit()
    {
        if(_editor == null || _table == null || _editColumn == -1)
        {
            return;
        }
        int row = _editRow;
        int column = _editColumn;
        string text = _editor.Text;
        ResetEditCell();
        _editor.Visible = false;
        if(row == HeaderRow)
        {
            _table.SetHeader(column, text);
        }
        else
        {
            _table.SetCell(row, column, text);
        }
        Recalculate();
        ResetChosenCell();
        Focus();
        Invalidate();
    }
    private void CancelEdit()
    {
        if(_editor == null || _table == null || _editColumn == -1)
        {
            return;
        }
        ResetEditCell();
        _editor.Visible = false;
        Focus();
        Invalidate();
    }
    private void Editor_LostFocus(object? sender, EventArgs e)
    {
        CommitEdit();
    }
    private void Editor_KeyDown(object? sender, KeyEventArgs e)
    {
        if(e.KeyCode == Keys.Enter)
        {
            CommitEdit();
            e.SuppressKeyPress = true;
            return;
        }
        if(e.KeyCode == Keys.Escape)
        {
            CancelEdit();
            e.SuppressKeyPress = true;
            return;
        }
    }
    public void AddRow()
    {
        if(_table == null)
        {
            return;
        }
        _table.AddRow();
        ResetChosenCell();
        Recalculate();
        Invalidate();
    }
    public void DeleteRow()
    {
        if(_table == null || _chosenRow == -1)
        {
            return;
        }
        _table.DeleteRow(_chosenRow);
        ResetChosenCell();
        Recalculate();
        Invalidate();
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        switch (e.KeyCode)
        {
            case Keys.Delete:
                OnDeletePressed();
                e.SuppressKeyPress = true;
            break;

            case Keys.Insert:
                AddRow();
                e.SuppressKeyPress = true;
            break;
        }
    }
    private void OnDeletePressed()
    {
        if(_chosenColumn == -1 || _chosenRow == -1)
        {
            return;
        }
        if(_chosenColumn == 0)
        {
            DeleteRow();
        }
        else
        {
            BeginEdit(_chosenRow, _chosenColumn, true);
        }
    }
    public void AddColumn()
    {
        if(_table == null){return;}
        string name = $"{_table.ColumnsCount}";
        _table.AddColumn("column " + name);
        ResetChosenCell();
        Recalculate();
        Invalidate();
    }
    public void DeleteColumn()
    {
        if(_table == null || _chosenColumn == -1 || _chosenColumn == 0){return;}
        _table.DeleteColumn(_chosenColumn);
        ResetChosenCell();
        Recalculate();
        Invalidate();
    }
}