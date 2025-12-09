namespace Tyuiu.MalkovaMS.Sprint6.Task6.V8
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panelTop_MMS = new Panel();
            buttonHelp_MMS = new Button();
            buttonDone_MMS = new Button();
            buttonOpenFile_MMS = new Button();
            panelTask_MMS = new Panel();
            groupBoxTask_MMS = new GroupBox();
            textBoxTask_MMS = new TextBox();
            panelLeft_MMS = new Panel();
            groupBoxInPut_MMS = new GroupBox();
            textBoxLoadFromFile_MMS = new TextBox();
            panelRight_MMS = new Panel();
            groupBoxOutPut_MMS = new GroupBox();
            textBoxResult_MMS = new TextBox();
            splitterWork_MMS = new Splitter();
            openFileDialogTask_MMS = new OpenFileDialog();
            toolTipInfo_MMS = new ToolTip(components);
            panelTop_MMS.SuspendLayout();
            panelTask_MMS.SuspendLayout();
            groupBoxTask_MMS.SuspendLayout();
            panelLeft_MMS.SuspendLayout();
            groupBoxInPut_MMS.SuspendLayout();
            panelRight_MMS.SuspendLayout();
            groupBoxOutPut_MMS.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop_MMS
            // 
            panelTop_MMS.Controls.Add(buttonHelp_MMS);
            panelTop_MMS.Controls.Add(buttonDone_MMS);
            panelTop_MMS.Controls.Add(buttonOpenFile_MMS);
            panelTop_MMS.Dock = DockStyle.Top;
            panelTop_MMS.Location = new Point(0, 0);
            panelTop_MMS.Name = "panelTop_MMS";
            panelTop_MMS.Size = new Size(1297, 107);
            panelTop_MMS.TabIndex = 0;
            // 
            // buttonHelp_MMS
            // 
            buttonHelp_MMS.Image = (Image)resources.GetObject("buttonHelp_MMS.Image");
            buttonHelp_MMS.Location = new Point(1126, 12);
            buttonHelp_MMS.Name = "buttonHelp_MMS";
            buttonHelp_MMS.Size = new Size(159, 89);
            buttonHelp_MMS.TabIndex = 2;
            toolTipInfo_MMS.SetToolTip(buttonHelp_MMS, "Сведение о программе");
            buttonHelp_MMS.UseVisualStyleBackColor = true;
            buttonHelp_MMS.Click += buttonHelp_MMS_Click;
            // 
            // buttonDone_MMS
            // 
            buttonDone_MMS.Enabled = false;
            buttonDone_MMS.Image = (Image)resources.GetObject("buttonDone_MMS.Image");
            buttonDone_MMS.Location = new Point(178, 12);
            buttonDone_MMS.Name = "buttonDone_MMS";
            buttonDone_MMS.Size = new Size(159, 89);
            buttonDone_MMS.TabIndex = 1;
            toolTipInfo_MMS.SetToolTip(buttonDone_MMS, "Производит поиск в файле вхождения символа \"z\"\r\nи конкатенирует слова в которых находится символ");
            buttonDone_MMS.UseVisualStyleBackColor = true;
            buttonDone_MMS.Click += buttonDone_MMS_Click;
            // 
            // buttonOpenFile_MMS
            // 
            buttonOpenFile_MMS.Image = (Image)resources.GetObject("buttonOpenFile_MMS.Image");
            buttonOpenFile_MMS.Location = new Point(13, 12);
            buttonOpenFile_MMS.Name = "buttonOpenFile_MMS";
            buttonOpenFile_MMS.Size = new Size(159, 89);
            buttonOpenFile_MMS.TabIndex = 0;
            toolTipInfo_MMS.SetToolTip(buttonOpenFile_MMS, "Открыть файл\r\nВыберите нужный файл для обработки");
            buttonOpenFile_MMS.UseVisualStyleBackColor = true;
            buttonOpenFile_MMS.Click += buttonOpenFile_MMS_Click;
            // 
            // panelTask_MMS
            // 
            panelTask_MMS.Controls.Add(groupBoxTask_MMS);
            panelTask_MMS.Dock = DockStyle.Top;
            panelTask_MMS.Location = new Point(0, 107);
            panelTask_MMS.Name = "panelTask_MMS";
            panelTask_MMS.Size = new Size(1297, 111);
            panelTask_MMS.TabIndex = 1;
            // 
            // groupBoxTask_MMS
            // 
            groupBoxTask_MMS.Controls.Add(textBoxTask_MMS);
            groupBoxTask_MMS.Dock = DockStyle.Fill;
            groupBoxTask_MMS.Location = new Point(0, 0);
            groupBoxTask_MMS.Name = "groupBoxTask_MMS";
            groupBoxTask_MMS.Size = new Size(1297, 111);
            groupBoxTask_MMS.TabIndex = 0;
            groupBoxTask_MMS.TabStop = false;
            groupBoxTask_MMS.Text = "Условие:";
            // 
            // textBoxTask_MMS
            // 
            textBoxTask_MMS.Dock = DockStyle.Fill;
            textBoxTask_MMS.Location = new Point(3, 27);
            textBoxTask_MMS.Multiline = true;
            textBoxTask_MMS.Name = "textBoxTask_MMS";
            textBoxTask_MMS.ReadOnly = true;
            textBoxTask_MMS.Size = new Size(1291, 81);
            textBoxTask_MMS.TabIndex = 0;
            textBoxTask_MMS.Text = resources.GetString("textBoxTask_MMS.Text");
            // 
            // panelLeft_MMS
            // 
            panelLeft_MMS.Controls.Add(groupBoxInPut_MMS);
            panelLeft_MMS.Dock = DockStyle.Left;
            panelLeft_MMS.Location = new Point(0, 218);
            panelLeft_MMS.Name = "panelLeft_MMS";
            panelLeft_MMS.Size = new Size(687, 355);
            panelLeft_MMS.TabIndex = 2;
            // 
            // groupBoxInPut_MMS
            // 
            groupBoxInPut_MMS.Controls.Add(textBoxLoadFromFile_MMS);
            groupBoxInPut_MMS.Dock = DockStyle.Fill;
            groupBoxInPut_MMS.Location = new Point(0, 0);
            groupBoxInPut_MMS.Name = "groupBoxInPut_MMS";
            groupBoxInPut_MMS.Size = new Size(687, 355);
            groupBoxInPut_MMS.TabIndex = 0;
            groupBoxInPut_MMS.TabStop = false;
            groupBoxInPut_MMS.Text = "Ввод:";
            // 
            // textBoxLoadFromFile_MMS
            // 
            textBoxLoadFromFile_MMS.Dock = DockStyle.Fill;
            textBoxLoadFromFile_MMS.Location = new Point(3, 27);
            textBoxLoadFromFile_MMS.Multiline = true;
            textBoxLoadFromFile_MMS.Name = "textBoxLoadFromFile_MMS";
            textBoxLoadFromFile_MMS.ReadOnly = true;
            textBoxLoadFromFile_MMS.ScrollBars = ScrollBars.Vertical;
            textBoxLoadFromFile_MMS.Size = new Size(681, 325);
            textBoxLoadFromFile_MMS.TabIndex = 0;
            // 
            // panelRight_MMS
            // 
            panelRight_MMS.Controls.Add(groupBoxOutPut_MMS);
            panelRight_MMS.Dock = DockStyle.Fill;
            panelRight_MMS.Location = new Point(687, 218);
            panelRight_MMS.Name = "panelRight_MMS";
            panelRight_MMS.Size = new Size(610, 355);
            panelRight_MMS.TabIndex = 3;
            // 
            // groupBoxOutPut_MMS
            // 
            groupBoxOutPut_MMS.Controls.Add(textBoxResult_MMS);
            groupBoxOutPut_MMS.Dock = DockStyle.Fill;
            groupBoxOutPut_MMS.Location = new Point(0, 0);
            groupBoxOutPut_MMS.Name = "groupBoxOutPut_MMS";
            groupBoxOutPut_MMS.Size = new Size(610, 355);
            groupBoxOutPut_MMS.TabIndex = 0;
            groupBoxOutPut_MMS.TabStop = false;
            groupBoxOutPut_MMS.Text = "Вывод:";
            // 
            // textBoxResult_MMS
            // 
            textBoxResult_MMS.Dock = DockStyle.Fill;
            textBoxResult_MMS.Location = new Point(3, 27);
            textBoxResult_MMS.Multiline = true;
            textBoxResult_MMS.Name = "textBoxResult_MMS";
            textBoxResult_MMS.ReadOnly = true;
            textBoxResult_MMS.ScrollBars = ScrollBars.Vertical;
            textBoxResult_MMS.Size = new Size(604, 325);
            textBoxResult_MMS.TabIndex = 1;
            // 
            // splitterWork_MMS
            // 
            splitterWork_MMS.Location = new Point(687, 218);
            splitterWork_MMS.Name = "splitterWork_MMS";
            splitterWork_MMS.Size = new Size(4, 355);
            splitterWork_MMS.TabIndex = 4;
            splitterWork_MMS.TabStop = false;
            // 
            // openFileDialogTask_MMS
            // 
            openFileDialogTask_MMS.FileName = "openFileDialog1";
            // 
            // toolTipInfo_MMS
            // 
            toolTipInfo_MMS.ToolTipIcon = ToolTipIcon.Info;
            toolTipInfo_MMS.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1297, 573);
            Controls.Add(splitterWork_MMS);
            Controls.Add(panelRight_MMS);
            Controls.Add(panelLeft_MMS);
            Controls.Add(panelTask_MMS);
            Controls.Add(panelTop_MMS);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 8 | Малькова М. С.";
            panelTop_MMS.ResumeLayout(false);
            panelTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.PerformLayout();
            panelLeft_MMS.ResumeLayout(false);
            groupBoxInPut_MMS.ResumeLayout(false);
            groupBoxInPut_MMS.PerformLayout();
            panelRight_MMS.ResumeLayout(false);
            groupBoxOutPut_MMS.ResumeLayout(false);
            groupBoxOutPut_MMS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_MMS;
        private Panel panelTask_MMS;
        private Panel panelLeft_MMS;
        private Panel panelRight_MMS;
        private Splitter splitterWork_MMS;
        private GroupBox groupBoxTask_MMS;
        private TextBox textBoxTask_MMS;
        private GroupBox groupBoxInPut_MMS;
        private GroupBox groupBoxOutPut_MMS;
        private TextBox textBoxLoadFromFile_MMS;
        private TextBox textBoxResult_MMS;
        private Button buttonOpenFile_MMS;
        private Button buttonHelp_MMS;
        private Button buttonDone_MMS;
        private OpenFileDialog openFileDialogTask_MMS;
        private ToolTip toolTipInfo_MMS;
    }
}
