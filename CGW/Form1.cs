using System.Text;

namespace CGW;

public partial class Form1 : Form
{
    TableViewClass tableViewClass = new TableViewClass();
    private string? _currentFilePath;
    public Form1()
    {
        InitializeComponent();
        ClientSize = new Size(520, 390);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        tableViewClass.Dock = DockStyle.Fill;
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
        MessageBox.Show("Програма показу таблиць \nРозрахунково-графічна робота з дисципліни Об'єктно-орієнтоване програмування, завдання 3. \nАвтор: Брагар Артем Сергійович, група ІМ-53 \nМожливості: \n відкриття й запис таблиць у текстовому форматі Delimited ASCII (комірки розділені табуляцією, перший рядок містить назви стовпчиків); \n прокрутка таблиці по горизонталі та вертикалі; \n сортування за стовпчиком: права кнопка миші на заголовку (за зростанням -> за спаданням -> без сортування). \nФайл -> Відкрити...: завантажити таблицю з файлу. \nФайл -> Записати / Записати як...: зберегти таблицю.");
    }
    private void SaveItem_Click(object? sender, EventArgs e)
    {
        if(_currentFilePath != null)
        {
            TryWriteTableFile(_currentFilePath);
        }
        else
        {
            AskPathAndWrite();
        }
    }
    private void SaveAsItem_Click(object? sender, EventArgs e)
    {
        AskPathAndWrite();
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
                _currentFilePath = path;
                if(result.SkippedLines.Count != 0)
                {
                    string skippedLinesText = string.Join(", ", result.SkippedLines);
                    MessageBox.Show("пропущені рядки: " + skippedLinesText);
                }
            }
            catch(InvalidDataException ex)
            {
                MessageBox.Show("формат: " + ex.Message);
            }
            catch(IOException ex) 
            {
                MessageBox.Show("файл: " + ex.Message);
            }
            catch(UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    private bool TryWriteTableFile(string path)
    {
        if(tableViewClass.CurrentTable == null)
        {
            MessageBox.Show("Записувати нічого");
            return false;
        }
        try
        {
            DelimitedTextFile.WriteTableFile(tableViewClass.CurrentTable, path);
            _currentFilePath = path;
            return true;
        }
        catch(IOException ex)
        {
            MessageBox.Show("файл: " + ex.Message);
        }
        catch(UnauthorizedAccessException ex)
        {
            MessageBox.Show(ex.Message);
        }
        return false;
    }
    private void AskPathAndWrite()
    {
        using(SaveFileDialog dialog = new SaveFileDialog())
        {
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            dialog.FileName = "MyTable.txt";
            if(_currentFilePath != null)
            {
                dialog.FileName = Path.GetFileName(_currentFilePath);
            }
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                TryWriteTableFile(dialog.FileName);
            }
        }
    }
}
