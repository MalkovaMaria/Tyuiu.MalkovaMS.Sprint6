using Tyuiu.MalkovaMS.Sprint6.Task3.V5.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task3.V5
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5] { { 30, -20, 7, -8, 9 },
                                      { 32, 17, -14, -7, 33 },
                                      { 19, -19, -13, 14, -20 },
                                      { 11, 30, -1, 26, 6},
                                      { 30, -15, -20, -5, 15 } };
        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrix_MMS.ColumnCount = columns;
            dataGridViewMatrix_MMS.RowCount = rows;
            dataGridViewResult_MMS.ColumnCount = columns;
            dataGridViewResult_MMS.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix_MMS.Columns[i].Width = 50;
                dataGridViewResult_MMS.Columns[i].Width = 50;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_MMS.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_MMS_Click(object sender, EventArgs e)
        {
            int[,] result_matrix = ds.Calculate(mtrx);

            int rows = result_matrix.GetUpperBound(0) + 1;
            int columns = result_matrix.Length / rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult_MMS.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }
        private void buttonhelp_MMS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студентка группы ИИПб-25-1 Малькова Мария Сергеевна", "Сообщение", MessageBoxButtons.OK);
        }
    }
}
