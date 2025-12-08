using Tyuiu.MalkovaMS.Sprint6.Task6.V8.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task6.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        string openFilePath;
        DataService ds = new DataService();
        private void buttonDone_MMS_Click(object sender, EventArgs e)
        {
            textBoxResult_MMS.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonOpenFile_MMS_Click(object sender, EventArgs e)
        {
            openFileDialogTask_MMS.ShowDialog();
            openFilePath = openFileDialogTask_MMS.FileName;
            textBoxLoadFromFile_MMS.Text = File.ReadAllText(openFilePath);
            groupBoxOutPut_MMS.Text = groupBoxOutPut_MMS.Text + " " + openFileDialogTask_MMS.FileName;
            buttonDone_MMS.Enabled = true;
        }

        private void buttonHelp_MMS_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}
