namespace CGW;
public class CellEditedEventArgs : EventArgs
{
    public int Row {get;}
    public int Column {get;}
    public string Text {get;}
    public CellEditedEventArgs(int row, int column, string text)
    {
        Row = row;
        Column = column;
        Text = text;
    }
}