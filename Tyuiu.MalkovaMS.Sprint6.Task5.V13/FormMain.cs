using System;
using Tyuiu.MalkovaMS.Sprint6.Task5.V13.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task5.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = @"C:\DataSprint6\InPutDataFileTask5V13.txt";

        private void buttonDone_MMS_Click(object sender, EventArgs e)
        {
            dataGridViewNums_MMS.ColumnCount = 2;
            dataGridViewNums_MMS.Columns[0].Width = 20;
            dataGridViewNums_MMS.Columns[1].Width = 50;

            this.chartDiag_MMS.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartDiag_MMS.ChartAreas[0].AxisY.Title = "Ось Y";

            chartDiag_MMS.Series[0].Points.Clear();

            double[] numsMass = ds.LoadFromDataFile(path);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridViewNums_MMS.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chartDiag_MMS.Series[0].Points.AddXY(i, numsMass[i]);
            }
        }

        private void buttonOpenFile_MMS_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonHelp_MMS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студентка группы ИИПб-25-1 Малькова Мария Сергеевна", "Сообщение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
