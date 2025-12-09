using Tyuiu.MalkovaMS.Sprint6.Task7.V1.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task7.V1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            openFileDialogTask_MMS.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogMatrix_MMS.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы(*.*)|*.*";
        }
        DataService ds = new DataService();
        static int rows;
        static int columns;
        static string openFilePath;

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);

            fileData = fileData.Replace("\n", "\r");
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }
            return arrayValues;
        }

        private void buttonHelp_MMS_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void buttonDone_MMS_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = new int[rows, columns];
            arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOut_MMS.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }
            buttonSaveFile_MMS.Enabled = true;
        }

        private void buttonOpenFile_MMS_Click(object sender, EventArgs e)
        {
            openFileDialogTask_MMS.ShowDialog();
            openFilePath = openFileDialogTask_MMS.FileName;

            int[,] arrayValues = new int[rows, columns];

            arrayValues = LoadFromFileData(openFilePath);

            dataGridViewIn_MMS.ColumnCount = columns;
            dataGridViewIn_MMS.RowCount = rows;
            dataGridViewOut_MMS.ColumnCount = columns;
            dataGridViewOut_MMS.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewIn_MMS.Columns[i].Width = 40;
                dataGridViewOut_MMS.Columns[i].Width = 40;
            }

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewIn_MMS.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }
            arrayValues = ds.GetMatrix(openFilePath);
            buttonDone_MMS.Enabled = true;
        }

        private void buttonSaveFile_MMS_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_MMS.FileName = "OutPutFileTask7V1.csv";
            saveFileDialogMatrix_MMS.InitialDirectory = @"C:\DataSprint6";
            saveFileDialogMatrix_MMS.ShowDialog();

            string path = saveFileDialogMatrix_MMS.FileName;

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;

            if (fileExists)
            {
                File.Delete(path);
            }

            int rows = dataGridViewOut_MMS.RowCount;
            int columns = dataGridViewOut_MMS.ColumnCount;

            string str = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                    {
                        str = str + dataGridViewOut_MMS.Rows[i].Cells[j].Value + "; ";
                    }
                    else
                    {
                        str = str + dataGridViewOut_MMS.Rows[i].Cells[j].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewIn_MMS.ColumnCount = 50;
            dataGridViewOut_MMS.ColumnCount = 50;

            dataGridViewOut_MMS.RowCount = 50;
            dataGridViewIn_MMS.RowCount = 50;

            panelLeft_MMS.Width = this.Width / 2;

            for (int i = 0; i < 50; i++)
            {
                dataGridViewIn_MMS.Columns[i].Width = 25;
                dataGridViewOut_MMS.Columns[i].Width = 25;
            }
        }

        private void buttonOpenFile_MMS_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MMS.ToolTipTitle = "Открыть файл";
        }

        private void buttonDone_MMS_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MMS.ToolTipTitle = "Выполнить";
        }

        private void buttonSaveFile_MMS_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MMS.ToolTipTitle = "Сохранить в файл";
        }

        private void buttonHelp_MMS_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MMS.ToolTipTitle = "Справка";
        }
    }
}
