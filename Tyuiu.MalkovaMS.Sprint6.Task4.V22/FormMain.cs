using System;
using System.IO;
using Tyuiu.MalkovaMS.Sprint6.Task4.V22.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task4.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonDone_MMS_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_MMS.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_MMS.Text);
                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction_MMS.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_MMS.ChartAreas[0].AxisY.Title = "Ось Y";

                textBoxResult_MMS.Text = "";

                chartFunction_MMS.Series[0].Points.Clear();
                for (int i = 0; i <= len - 1; i++)
                {
                    this.chartFunction_MMS.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxResult_MMS.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_MMS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студентка группы ИИПб-25-1 Малькова Мария Сергеевна", "Сообщение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonSave_MMS_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V22.txt");
                File.WriteAllText(path, textBoxResult_MMS.Text);

                DialogResult dialogResult = MessageBox.Show("Файл " + path + " сохранен успешно!\n Открыть его в блокноте?",
                    "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
