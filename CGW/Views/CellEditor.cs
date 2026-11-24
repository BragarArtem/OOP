namespace CGW;
public class CellEditor
{
    private readonly Control _parent;
    private readonly TextBox _editor;
    private int _editRow = -1;
    private int _editColumn = -1;

    public event EventHandler<CellEditedEventArgs>? Edited;
    public CellEditor(Control parent)
    {
        _parent = parent;
        _editor = new TextBox();
        _editor.Visible = false;
        _editor.Controls.Add(_editor);
        _editor.KeyDown += Editor_KeyDown;
        _editor.LostFocus += Editor_LostFocus;
    }
    public void Begin(int row, int column, Rectangle bounds, string text, Font font)
    {
        _editRow = row;
        _editColumn = column;
        _editor.Bounds = bounds;
        _editor.Text = text;
        _editor.Font = font;
        _editor.Visible = true;
        _editor.Focus();
        _editor.SelectAll();
    }
    private void ResetEditCell()
    {
        _editColumn = -1;
        _editRow = -1;
    }
    public void Cancel()
    {
        if(_editColumn == -1){return;}
        ResetEditCell();
        _editor.Visible = false;
        _parent.Focus();
        _parent.Invalidate();
    }
    private void Commit()
    {
        if(_editColumn == -1){return;}
        int row = _editRow;
        int column = _editColumn;
        string text = _editor.Text;
        ResetEditCell();
        _editor.Visible = false;
        Edited?.Invoke(this, new CellEditedEventArgs(row, column, text));
    }
    private void Editor_LostFocus(object? sender, EventArgs e)
    {
        Commit();
    }
    private void Editor_KeyDown(object? sender, KeyEventArgs e)
    {
        if(e.KeyCode == Keys.Enter)
        {
            Commit();
            e.SuppressKeyPress = true;
            return;
        }
        if(e.KeyCode == Keys.Escape)
        {
            Cancel();
            e.SuppressKeyPress = true;
            return;
        }
    }
}