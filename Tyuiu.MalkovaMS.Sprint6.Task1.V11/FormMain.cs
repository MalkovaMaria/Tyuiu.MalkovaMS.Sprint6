using System.Xml.Xsl;
using Tyuiu.MalkovaMS.Sprint6.Task1.V11.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task1.V11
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

                string strLine;

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);
                textBoxResult_MMS.Text = "";
                textBoxResult_MMS.AppendText("+----------+-----------+" + Environment.NewLine);
                textBoxResult_MMS.AppendText("|     X    |    f(x)   |" + Environment.NewLine);
                textBoxResult_MMS.AppendText("+----------+-----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,5:d}     |  {1,6:f2}   |", startStep, valueArray[i]);
                    textBoxResult_MMS.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }
                textBoxResult_MMS.AppendText("+----------+-----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void buttonhelp_MMS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студентка группы ИИПб-25-1 Малькова Мария Сергеевна", "Сообщение", MessageBoxButtons.OK);
        }

    }
}
