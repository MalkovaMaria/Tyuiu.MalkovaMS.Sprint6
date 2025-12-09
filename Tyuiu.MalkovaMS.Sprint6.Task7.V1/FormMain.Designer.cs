namespace Tyuiu.MalkovaMS.Sprint6.Task7.V1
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
            panelTask_MMS = new Panel();
            groupBoxTask_MMS = new GroupBox();
            textBoxTask_MMS = new TextBox();
            panelLeft_MMS = new Panel();
            groupBoxInPut_MMS = new GroupBox();
            dataGridViewIn_MMS = new DataGridView();
            panelRight_MMS = new Panel();
            groupBoxOutPut_MMS = new GroupBox();
            dataGridViewOut_MMS = new DataGridView();
            splitterWork_MMS = new Splitter();
            buttonOpenFile_MMS = new Button();
            buttonDone_MMS = new Button();
            buttonSaveFile_MMS = new Button();
            panelButtons_MMS = new Panel();
            buttonHelp_MMS = new Button();
            openFileDialogTask_MMS = new OpenFileDialog();
            toolTipButton_MMS = new ToolTip(components);
            saveFileDialogMatrix_MMS = new SaveFileDialog();
            panelTask_MMS.SuspendLayout();
            groupBoxTask_MMS.SuspendLayout();
            panelLeft_MMS.SuspendLayout();
            groupBoxInPut_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_MMS).BeginInit();
            panelRight_MMS.SuspendLayout();
            groupBoxOutPut_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_MMS).BeginInit();
            panelButtons_MMS.SuspendLayout();
            SuspendLayout();
            // 
            // panelTask_MMS
            // 
            panelTask_MMS.Controls.Add(groupBoxTask_MMS);
            panelTask_MMS.Dock = DockStyle.Top;
            panelTask_MMS.Location = new Point(0, 126);
            panelTask_MMS.Name = "panelTask_MMS";
            panelTask_MMS.Size = new Size(1309, 133);
            panelTask_MMS.TabIndex = 1;
            // 
            // groupBoxTask_MMS
            // 
            groupBoxTask_MMS.Controls.Add(textBoxTask_MMS);
            groupBoxTask_MMS.Dock = DockStyle.Fill;
            groupBoxTask_MMS.Location = new Point(0, 0);
            groupBoxTask_MMS.Name = "groupBoxTask_MMS";
            groupBoxTask_MMS.Size = new Size(1309, 133);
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
            textBoxTask_MMS.Size = new Size(1303, 103);
            textBoxTask_MMS.TabIndex = 0;
            textBoxTask_MMS.Text = resources.GetString("textBoxTask_MMS.Text");
            // 
            // panelLeft_MMS
            // 
            panelLeft_MMS.BackColor = SystemColors.Control;
            panelLeft_MMS.Controls.Add(groupBoxInPut_MMS);
            panelLeft_MMS.Dock = DockStyle.Left;
            panelLeft_MMS.Location = new Point(0, 259);
            panelLeft_MMS.Name = "panelLeft_MMS";
            panelLeft_MMS.Size = new Size(648, 381);
            panelLeft_MMS.TabIndex = 2;
            // 
            // groupBoxInPut_MMS
            // 
            groupBoxInPut_MMS.Controls.Add(dataGridViewIn_MMS);
            groupBoxInPut_MMS.Dock = DockStyle.Fill;
            groupBoxInPut_MMS.Location = new Point(0, 0);
            groupBoxInPut_MMS.Margin = new Padding(10);
            groupBoxInPut_MMS.Name = "groupBoxInPut_MMS";
            groupBoxInPut_MMS.Size = new Size(648, 381);
            groupBoxInPut_MMS.TabIndex = 0;
            groupBoxInPut_MMS.TabStop = false;
            groupBoxInPut_MMS.Text = "Ввод:";
            // 
            // dataGridViewIn_MMS
            // 
            dataGridViewIn_MMS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_MMS.ColumnHeadersVisible = false;
            dataGridViewIn_MMS.Dock = DockStyle.Fill;
            dataGridViewIn_MMS.Location = new Point(3, 27);
            dataGridViewIn_MMS.Name = "dataGridViewIn_MMS";
            dataGridViewIn_MMS.RowHeadersVisible = false;
            dataGridViewIn_MMS.RowHeadersWidth = 62;
            dataGridViewIn_MMS.Size = new Size(642, 351);
            dataGridViewIn_MMS.TabIndex = 0;
            // 
            // panelRight_MMS
            // 
            panelRight_MMS.BackColor = SystemColors.Control;
            panelRight_MMS.Controls.Add(groupBoxOutPut_MMS);
            panelRight_MMS.Dock = DockStyle.Fill;
            panelRight_MMS.Location = new Point(648, 259);
            panelRight_MMS.Name = "panelRight_MMS";
            panelRight_MMS.Size = new Size(661, 381);
            panelRight_MMS.TabIndex = 3;
            // 
            // groupBoxOutPut_MMS
            // 
            groupBoxOutPut_MMS.Controls.Add(dataGridViewOut_MMS);
            groupBoxOutPut_MMS.Dock = DockStyle.Fill;
            groupBoxOutPut_MMS.Location = new Point(0, 0);
            groupBoxOutPut_MMS.Name = "groupBoxOutPut_MMS";
            groupBoxOutPut_MMS.Size = new Size(661, 381);
            groupBoxOutPut_MMS.TabIndex = 0;
            groupBoxOutPut_MMS.TabStop = false;
            groupBoxOutPut_MMS.Text = "Вывод:";
            // 
            // dataGridViewOut_MMS
            // 
            dataGridViewOut_MMS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_MMS.ColumnHeadersVisible = false;
            dataGridViewOut_MMS.Dock = DockStyle.Fill;
            dataGridViewOut_MMS.Location = new Point(3, 27);
            dataGridViewOut_MMS.Name = "dataGridViewOut_MMS";
            dataGridViewOut_MMS.RowHeadersVisible = false;
            dataGridViewOut_MMS.RowHeadersWidth = 62;
            dataGridViewOut_MMS.Size = new Size(655, 351);
            dataGridViewOut_MMS.TabIndex = 0;
            // 
            // splitterWork_MMS
            // 
            splitterWork_MMS.Location = new Point(648, 259);
            splitterWork_MMS.Name = "splitterWork_MMS";
            splitterWork_MMS.Size = new Size(4, 381);
            splitterWork_MMS.TabIndex = 4;
            splitterWork_MMS.TabStop = false;
            // 
            // buttonOpenFile_MMS
            // 
            buttonOpenFile_MMS.Image = (Image)resources.GetObject("buttonOpenFile_MMS.Image");
            buttonOpenFile_MMS.Location = new Point(12, 12);
            buttonOpenFile_MMS.Name = "buttonOpenFile_MMS";
            buttonOpenFile_MMS.Size = new Size(156, 108);
            buttonOpenFile_MMS.TabIndex = 0;
            toolTipButton_MMS.SetToolTip(buttonOpenFile_MMS, "Открыть файл для обработки данных в форме CSV\r\n");
            buttonOpenFile_MMS.UseVisualStyleBackColor = true;
            buttonOpenFile_MMS.Click += buttonOpenFile_MMS_Click;
            buttonOpenFile_MMS.MouseEnter += buttonOpenFile_MMS_MouseEnter;
            // 
            // buttonDone_MMS
            // 
            buttonDone_MMS.Enabled = false;
            buttonDone_MMS.Image = (Image)resources.GetObject("buttonDone_MMS.Image");
            buttonDone_MMS.Location = new Point(174, 12);
            buttonDone_MMS.Name = "buttonDone_MMS";
            buttonDone_MMS.Size = new Size(156, 108);
            buttonDone_MMS.TabIndex = 1;
            toolTipButton_MMS.SetToolTip(buttonDone_MMS, "Выполнить обработку данных");
            buttonDone_MMS.UseVisualStyleBackColor = true;
            buttonDone_MMS.Click += buttonDone_MMS_Click;
            buttonDone_MMS.MouseEnter += buttonDone_MMS_MouseEnter;
            // 
            // buttonSaveFile_MMS
            // 
            buttonSaveFile_MMS.Enabled = false;
            buttonSaveFile_MMS.Image = (Image)resources.GetObject("buttonSaveFile_MMS.Image");
            buttonSaveFile_MMS.Location = new Point(336, 12);
            buttonSaveFile_MMS.Name = "buttonSaveFile_MMS";
            buttonSaveFile_MMS.Size = new Size(156, 108);
            buttonSaveFile_MMS.TabIndex = 2;
            toolTipButton_MMS.SetToolTip(buttonSaveFile_MMS, "Сохранить обработанные данные в файл в формате CSV");
            buttonSaveFile_MMS.UseVisualStyleBackColor = true;
            buttonSaveFile_MMS.Click += buttonSaveFile_MMS_Click;
            buttonSaveFile_MMS.MouseEnter += buttonSaveFile_MMS_MouseEnter;
            // 
            // panelButtons_MMS
            // 
            panelButtons_MMS.Controls.Add(buttonHelp_MMS);
            panelButtons_MMS.Controls.Add(buttonSaveFile_MMS);
            panelButtons_MMS.Controls.Add(buttonDone_MMS);
            panelButtons_MMS.Controls.Add(buttonOpenFile_MMS);
            panelButtons_MMS.Dock = DockStyle.Top;
            panelButtons_MMS.Location = new Point(0, 0);
            panelButtons_MMS.Name = "panelButtons_MMS";
            panelButtons_MMS.Size = new Size(1309, 126);
            panelButtons_MMS.TabIndex = 0;
            // 
            // buttonHelp_MMS
            // 
            buttonHelp_MMS.Image = (Image)resources.GetObject("buttonHelp_MMS.Image");
            buttonHelp_MMS.Location = new Point(1141, 12);
            buttonHelp_MMS.Name = "buttonHelp_MMS";
            buttonHelp_MMS.Size = new Size(156, 108);
            buttonHelp_MMS.TabIndex = 3;
            toolTipButton_MMS.SetToolTip(buttonHelp_MMS, "Сведение о программе");
            buttonHelp_MMS.UseVisualStyleBackColor = true;
            buttonHelp_MMS.Click += buttonHelp_MMS_Click;
            buttonHelp_MMS.MouseEnter += buttonHelp_MMS_MouseEnter;
            // 
            // openFileDialogTask_MMS
            // 
            openFileDialogTask_MMS.FileName = "openFileDialog1";
            // 
            // toolTipButton_MMS
            // 
            toolTipButton_MMS.ForeColor = SystemColors.HotTrack;
            toolTipButton_MMS.IsBalloon = true;
            toolTipButton_MMS.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1309, 640);
            Controls.Add(splitterWork_MMS);
            Controls.Add(panelRight_MMS);
            Controls.Add(panelLeft_MMS);
            Controls.Add(panelTask_MMS);
            Controls.Add(panelButtons_MMS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 7 | Вариант 1 | Малькова М. С.";
            panelTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.PerformLayout();
            panelLeft_MMS.ResumeLayout(false);
            groupBoxInPut_MMS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_MMS).EndInit();
            panelRight_MMS.ResumeLayout(false);
            groupBoxOutPut_MMS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_MMS).EndInit();
            panelButtons_MMS.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panelTask_MMS;
        private Panel panelLeft_MMS;
        private Panel panelRight_MMS;
        private Splitter splitterWork_MMS;
        private GroupBox groupBoxTask_MMS;
        private TextBox textBoxTask_MMS;
        private GroupBox groupBoxInPut_MMS;
        private DataGridView dataGridViewIn_MMS;
        private GroupBox groupBoxOutPut_MMS;
        private DataGridView dataGridViewOut_MMS;
        private Button buttonOpenFile_MMS;
        private Button buttonDone_MMS;
        private Button buttonSaveFile_MMS;
        private Panel panelButtons_MMS;
        private Button buttonHelp_MMS;
        private OpenFileDialog openFileDialogTask_MMS;
        private ToolTip toolTipButton_MMS;
        private SaveFileDialog saveFileDialogMatrix_MMS;
    }
}
