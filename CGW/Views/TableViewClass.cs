using System.ComponentModel;

namespace CGW;
public class TableViewClass : ScrollableControl
{
    public int HeaderHeight
    {
        get
        {
            return _layout.HeaderHeight;
        }
    }
    private int _chosenColumn = -1;
    private int _chosenRow = -1;
    private TableModel? _table;
    private readonly CellEditor _cellEditor;
    private readonly TableLayout _layout = new TableLayout();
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
        BackColor = SystemColors.Window;
        _cellEditor = new CellEditor(this);
        _cellEditor.Edited += CellEditor_Edited;
    }
    private void ResetChosenCell()
    {
        _chosenColumn = -1;
        _chosenRow = -1;
    }
    private void Recalculate()
    {
        _layout.Recalculate(_table, Font);
        AutoScrollMinSize = _layout.ContentSize;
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
        return _layout.GetCellBorders(row, column, AutoScrollPosition);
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
            Rectangle cell = GetCellBorders(TableLayout.HeaderRow, i);
            g.DrawRectangle(Pens.Black, cell);
            Rectangle textBox = new Rectangle(cell.X + TableLayout.CellGap, cell.Y + TableLayout.CellGap, cell.Width - 2 * TableLayout.CellGap, cell.Height - 2 * TableLayout.CellGap);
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
                Rectangle textBox = new Rectangle(cell.X + TableLayout.CellGap, cell.Y + TableLayout.CellGap, cell.Width - 2 * TableLayout.CellGap, cell.Height - 2 * TableLayout.CellGap);
                Color textColor = isSelected ? SystemColors.HighlightText : Color.Black;
                TextRenderer.DrawText(g, _table.Rows[i][j], Font, textBox, textColor, TextFormatFlags.Left|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|TextFormatFlags.EndEllipsis);
            }
        }
    }
    private int FindColumnAt(int x)
    {
        return _layout.FindColumnAt(x, AutoScrollPosition);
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
            BeginEdit(TableLayout.HeaderRow, column, false);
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
        _cellEditor.Cancel();
        Invalidate();
    }
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        _cellEditor.Cancel();
        Invalidate();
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
        return _layout.FindRowAt(y, AutoScrollPosition);
    }
    private void SelectCellAt(int x, int y)
    {
        int row = FindRowAt(y);
        int column = FindColumnAt(x);
        if(row == -1 || column == -1)
        {
            ResetChosenCell();
        }
        else
        {
            _chosenColumn = column;
            _chosenRow = row;
        }
        Invalidate();
    }
    private void BeginEdit(int row, int column, bool isTextCleared)
    {
        if(_table == null || column == 0)
        {
            return;
        }
        string text;
        if (isTextCleared)
        {
            text = "";
        }
        else if(row == TableLayout.HeaderRow)
        {
            text = _table.ColumnNames[column];
        }
        else
        {
            text = _table.Rows[row][column];
        }
        _cellEditor.Begin(row, column, GetCellBorders(row, column), text, Font);

    }
    private void CellEditor_Edited(object? sender, CellEditedEventArgs e)
    {
        if(_table == null){return;}
        if(e.Row == TableLayout.HeaderRow)
        {
            _table.SetHeader(e.Column, e.Text);
        }
        else
        {
            _table.SetCell(e.Row, e.Column, e.Text);
        }
        Recalculate();
        ResetChosenCell();
        Focus();
        Invalidate();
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