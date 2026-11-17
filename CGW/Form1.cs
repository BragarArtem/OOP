using System.Text;

namespace CGW;

public partial class Form1 : Form
{
    TableViewClass tableViewClass = new TableViewClass();
    public Form1()
    {
        InitializeComponent();
        tableViewClass.Dock = DockStyle.Fill;
        Controls.Add(tableViewClass);
        tableViewClass.BringToFront();
        LoadResult result = DelimitedTextFile.ReadTableFile(@"C:\Users\braga\Downloads\test.txt"); 
        tableViewClass.CurrentTable = result.Table;
    }
}
