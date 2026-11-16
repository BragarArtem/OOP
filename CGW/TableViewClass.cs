using System.ComponentModel;

namespace CGW;
public class TableViewClass : ScrollableControl
{
    public int RowHeight {get; } = 20;
    public int HeaderHeight {get; } = 20;
    private int[] _сolumnWidths = new int[0];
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
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
    }
}