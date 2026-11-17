using System.Text;

namespace CGW;

public partial class Form1 : Form
{
    
    TableViewClass tableViewClass = new TableViewClass();
    public Form1()
    {
        InitializeComponent();
        ClientSize = new Size(1080, 720);
        Dock = DockStyle.Fill;
        Controls.Add(tableViewClass);
        tableViewClass.BringToFront();
        CreateMenu();
    }
    private void CreateMenu()
    {
        MenuStrip menuStrip = new MenuStrip();
        ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");
        ToolStripMenuItem helpMenu = new ToolStripMenuItem("Довідка");

        ToolStripMenuItem saveItem = new ToolStripMenuItem("Збергети");
        ToolStripMenuItem saveAsItem = new ToolStripMenuItem("Зберегти як...");
        ToolStripMenuItem loadItem = new ToolStripMenuItem("Відкрити...");
        ToolStripMenuItem infoItem = new ToolStripMenuItem("Про програму");

        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        menuStrip.Items.Add(fileMenu);
        menuStrip.Items.Add(helpMenu);
        fileMenu.DropDownItems.Add(saveItem);
        fileMenu.DropDownItems.Add(saveAsItem);
        fileMenu.DropDownItems.Add(loadItem);
        helpMenu.DropDownItems.Add(infoItem);

        infoItem.Click += InfoItem_Click;
        saveItem.Click += SaveItem_Click;
        saveAsItem.Click += SaveAsItem_Click;
        loadItem.Click += LoadItem_Click;
    }
    private void InfoItem_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("");
    }
    private void SaveItem_Click(object? sender, EventArgs e)
    {
        
    }
    private void SaveAsItem_Click(object? sender, EventArgs e)
    {
        using(SaveFileDialog dialog = new SaveFileDialog())
        {
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            dialog.FileName = "MyTable.txt";

            if(dialog.ShowDialog() == DialogResult.OK)
            {
            }
        }
    }
    private void LoadItem_Click(object? sender, EventArgs e)
    {
        using(OpenFileDialog dialog = new OpenFileDialog())
        {
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if(dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            string path = dialog.FileName;
            try
            {
                LoadResult result = DelimitedTextFile.ReadTableFile(path);
                tableViewClass.CurrentTable = result.Table;
                if(result.SkippedLines.Count == 0)
                {
                    string skippedLinesText = string.Join(", ", result.SkippedLines);
                    MessageBox.Show(skippedLinesText);
                }
            }
            catch(IOException ex) 
            {
                MessageBox.Show(ex.Message);
            } 
        }
    }
}
