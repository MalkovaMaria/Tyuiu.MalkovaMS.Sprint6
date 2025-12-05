using System.Windows.Forms.VisualStyles;
using Tyuiu.MalkovaMS.Sprint6.Task2.V17.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task2.V17
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_MMS.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_MMS.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction_MMS.Titles.Add("График функции");
                this.chartFunction_MMS.ChartAreas[0].AxisX.Title = "Ось X:";
                this.chartFunction_MMS.ChartAreas[0].AxisY.Title = "Ось Y:";

                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridViewFunction_MMS.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    this.chartFunction_MMS.Series[0].Points.AddXY(startStep, valueArray[i]);
                    startStep++;
                }

            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void buttonhelp_MMS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнила студентка группы ИИПб-25-1 Малькова Мария Сергеевна", "Сообщение", MessageBoxButtons.OK);
        }

        private void buttonDone_MMS_MouseEnter(object sender, EventArgs e)
        {
            buttonDone_MMS.BackColor = Color.Red;
        }
        private void buttonDone_MMS_MouseLeave(object sender, EventArgs e)
        {
            buttonDone_MMS.BackColor = Color.Green;
        }

        private void buttonDone_MMS_MouseDown(object sender, MouseEventArgs e)
        {
            buttonDone_MMS.BackColor = Color.Blue;
        }
    }


}
