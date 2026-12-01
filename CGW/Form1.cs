using System.Text;

namespace CGW;

public partial class Form1 : Form
{
    TableViewClass tableViewClass = new TableViewClass();
    private string? _currentFilePath;
    public Form1()
    {
        InitializeComponent();
        FormClosing += Form1_FormClosing;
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
        ToolStripMenuItem insertMenu = new ToolStripMenuItem("Правка");

        ToolStripMenuItem createItem = new ToolStripMenuItem("Створити");
        ToolStripMenuItem loadItem = new ToolStripMenuItem("Відкрити...");
        ToolStripMenuItem saveItem = new ToolStripMenuItem("Записати");
        ToolStripMenuItem saveAsItem = new ToolStripMenuItem("Записати як...");
        ToolStripMenuItem infoItem = new ToolStripMenuItem("Про програму");
        ToolStripMenuItem addRowItem = new ToolStripMenuItem("Додати рядок");
        ToolStripMenuItem addColumnItem = new ToolStripMenuItem("Додати колонку");
        ToolStripMenuItem deleteRowItem = new ToolStripMenuItem("Видалити обраний рядок");
        ToolStripMenuItem deleteColumnItem = new ToolStripMenuItem("Видалити обрану колонку");

        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        menuStrip.Items.Add(fileMenu);
        menuStrip.Items.Add(insertMenu);
        menuStrip.Items.Add(helpMenu);
        fileMenu.DropDownItems.Add(createItem);
        fileMenu.DropDownItems.Add(loadItem);
        fileMenu.DropDownItems.Add(saveItem);
        fileMenu.DropDownItems.Add(saveAsItem);
        helpMenu.DropDownItems.Add(infoItem);
        insertMenu.DropDownItems.Add(addRowItem);
        insertMenu.DropDownItems.Add(addColumnItem);
        insertMenu.DropDownItems.Add(deleteRowItem);
        insertMenu.DropDownItems.Add(deleteColumnItem);

        infoItem.Click += InfoItem_Click;
        createItem.Click += CreateItem_Click;
        saveItem.Click += SaveItem_Click;
        saveAsItem.Click += SaveAsItem_Click;
        loadItem.Click += LoadItem_Click;
        addRowItem.Click += AddRowItem_Click;
        addColumnItem.Click += AddColumnItem_Click;
        deleteRowItem.Click += DeleteRowItem_Click;
        deleteColumnItem.Click += DeleteColumnItem_Click;
    }
    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = !ConfirmDiscardChanges();
    }
    private void InfoItem_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Програма показу таблиць\n" +
            "Розрахунково-графічна робота з дисципліни «Об'єктно-орієнтоване програмування», завдання 3.\n" +
            "Автор: Брагар Артем Сергійович, група ІМ-53\n\n" +
            "Файл:\n" +
            " • Створити — нова таблиця з однією колонкою та одним порожнім рядком;\n" +
            " • Відкрити… — завантажити таблицю з текстового файлу Delimited ASCII (комірки розділені табуляцією, перший рядок містить назви стовпчиків; кодування UTF-8 або Windows-1251 визначається автоматично);\n" +
            " • Записати / Записати як… — зберегти таблицю у файл (UTF-8).\n" +
            " Перед створенням, відкриттям або закриттям програма пропонує зберегти незбережені зміни.\n\n" +
            "Правка:\n" +
            " • Додати рядок, Додати колонку;\n" +
            " • Видалити обраний рядок, Видалити обрану колонку.\n\n" +
            "Робота з таблицею:\n" +
            " • прокрутка по горизонталі та вертикалі;\n" +
            " • права кнопка миші на заголовку — сортування за стовпчиком (за зростанням → за спаданням → без сортування);\n" +
            " • клік по комірці — вибір; клік по номеру — вибір усього рядка;\n" +
            " • подвійний клік по комірці або назві стовпчика — редагування (Enter — зберегти, Esc — скасувати; прокручування чи клік в іншому місці також завершує редагування);\n" +
            " • Delete на вибраній комірці — очистити й ввести нове значення; на вибраному рядку — видалити рядок;\n" +
            " • Insert — додати рядок.");
    }
    private void CreateItem_Click(object? sender, EventArgs e)
    {
        if (!ConfirmDiscardChanges()){return;}
        TableModel table = TableModel.CreateEmpty();
        _currentFilePath = null;
        tableViewClass.CurrentTable = table;
    }
    private void SaveItem_Click(object? sender, EventArgs e)
    {
        SaveTable();
    }
    private void SaveAsItem_Click(object? sender, EventArgs e)
    {
        AskPathAndWrite();
    }
    private void LoadItem_Click(object? sender, EventArgs e)
    {
        if (!ConfirmDiscardChanges()){return;}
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
    private void AddRowItem_Click(object? sender, EventArgs e)
    {
        tableViewClass.AddRow();
    }
    private void AddColumnItem_Click(object? sender, EventArgs e)
    {
        tableViewClass.AddColumn();
    }
    private void DeleteRowItem_Click(object? sender, EventArgs e)
    {
        tableViewClass.DeleteRow();
    }
    private void DeleteColumnItem_Click(object? sender, EventArgs e)
    {
        try
        {
            tableViewClass.DeleteColumn();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
    private bool TryWriteTableFile(string path)
    {
        TableModel? table = tableViewClass.CurrentTable;
        if(table == null)
        {
            MessageBox.Show("Записувати нічого");
            return false;
        }
        try
        {
            DelimitedTextFile.WriteTableFile(table, path);
            table.ResetModified();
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
    private bool AskPathAndWrite()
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
                return false;
            }
            return TryWriteTableFile(dialog.FileName);
        }
    }
    private bool SaveTable()
    {
        if(_currentFilePath != null)
        {
            return TryWriteTableFile(_currentFilePath);
        }
        return AskPathAndWrite();
    }
    private bool ConfirmDiscardChanges()
    {
        TableModel? table = tableViewClass.CurrentTable;
        if(table == null || table.IsModified)
        {
            return true;
        }
        DialogResult answer = MessageBox.Show("Зберегти зміни?", "Незбережені зміни", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if(answer == DialogResult.Cancel)
        {
            return false;
        }
        if(answer == DialogResult.Yes)
        {
            return SaveTable();
        }
        return true;
    }
}
