namespace Tyuiu.MalkovaMS.Sprint6.Task5.V13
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panelTop_MMS = new Panel();
            buttonHelp_MMS = new Button();
            buttonOpenFile_MMS = new Button();
            buttonDone_MMS = new Button();
            groupBoxTask_MMS = new GroupBox();
            textBoxTask_MMS = new TextBox();
            panelLeft_MMS = new Panel();
            groupBoxOutPut_MMS = new GroupBox();
            dataGridViewNums_MMS = new DataGridView();
            panelFill_MMS = new Panel();
            chartDiag_MMS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            splitterWork_MMS = new Splitter();
            panelTop_MMS.SuspendLayout();
            groupBoxTask_MMS.SuspendLayout();
            panelLeft_MMS.SuspendLayout();
            groupBoxOutPut_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_MMS).BeginInit();
            panelFill_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiag_MMS).BeginInit();
            SuspendLayout();
            // 
            // panelTop_MMS
            // 
            panelTop_MMS.Controls.Add(buttonHelp_MMS);
            panelTop_MMS.Controls.Add(buttonOpenFile_MMS);
            panelTop_MMS.Controls.Add(buttonDone_MMS);
            panelTop_MMS.Controls.Add(groupBoxTask_MMS);
            panelTop_MMS.Dock = DockStyle.Top;
            panelTop_MMS.Location = new Point(0, 0);
            panelTop_MMS.Name = "panelTop_MMS";
            panelTop_MMS.Size = new Size(1246, 138);
            panelTop_MMS.TabIndex = 0;
            // 
            // buttonHelp_MMS
            // 
            buttonHelp_MMS.BackColor = Color.FromArgb(128, 255, 255);
            buttonHelp_MMS.Location = new Point(1111, 12);
            buttonHelp_MMS.Name = "buttonHelp_MMS";
            buttonHelp_MMS.Size = new Size(123, 120);
            buttonHelp_MMS.TabIndex = 3;
            buttonHelp_MMS.Text = "Справка";
            buttonHelp_MMS.UseVisualStyleBackColor = false;
            buttonHelp_MMS.Click += buttonHelp_MMS_Click;
            // 
            // buttonOpenFile_MMS
            // 
            buttonOpenFile_MMS.BackColor = Color.FromArgb(128, 128, 255);
            buttonOpenFile_MMS.Location = new Point(971, 12);
            buttonOpenFile_MMS.Name = "buttonOpenFile_MMS";
            buttonOpenFile_MMS.Size = new Size(123, 120);
            buttonOpenFile_MMS.TabIndex = 2;
            buttonOpenFile_MMS.Text = "Открыть файл";
            buttonOpenFile_MMS.UseVisualStyleBackColor = false;
            buttonOpenFile_MMS.Click += buttonOpenFile_MMS_Click;
            // 
            // buttonDone_MMS
            // 
            buttonDone_MMS.BackColor = Color.FromArgb(128, 255, 128);
            buttonDone_MMS.Location = new Point(833, 12);
            buttonDone_MMS.Name = "buttonDone_MMS";
            buttonDone_MMS.Size = new Size(123, 120);
            buttonDone_MMS.TabIndex = 1;
            buttonDone_MMS.Text = "Выполнить";
            buttonDone_MMS.UseVisualStyleBackColor = false;
            buttonDone_MMS.Click += buttonDone_MMS_Click;
            // 
            // groupBoxTask_MMS
            // 
            groupBoxTask_MMS.Controls.Add(textBoxTask_MMS);
            groupBoxTask_MMS.Location = new Point(12, 3);
            groupBoxTask_MMS.Name = "groupBoxTask_MMS";
            groupBoxTask_MMS.Size = new Size(798, 129);
            groupBoxTask_MMS.TabIndex = 0;
            groupBoxTask_MMS.TabStop = false;
            groupBoxTask_MMS.Text = "Условие:";
            // 
            // textBoxTask_MMS
            // 
            textBoxTask_MMS.BackColor = SystemColors.Menu;
            textBoxTask_MMS.BorderStyle = BorderStyle.None;
            textBoxTask_MMS.Location = new Point(9, 30);
            textBoxTask_MMS.Multiline = true;
            textBoxTask_MMS.Name = "textBoxTask_MMS";
            textBoxTask_MMS.ReadOnly = true;
            textBoxTask_MMS.Size = new Size(772, 87);
            textBoxTask_MMS.TabIndex = 0;
            textBoxTask_MMS.Text = "Прочитать данные из файла InPutDataFileTask5V13.txt. Вывести в DataGridView\r\nвсе числа, меньшие 10. Построить диаграмму по этим значениям.";
            // 
            // panelLeft_MMS
            // 
            panelLeft_MMS.Controls.Add(groupBoxOutPut_MMS);
            panelLeft_MMS.Dock = DockStyle.Left;
            panelLeft_MMS.Location = new Point(0, 138);
            panelLeft_MMS.Name = "panelLeft_MMS";
            panelLeft_MMS.Size = new Size(280, 499);
            panelLeft_MMS.TabIndex = 1;
            // 
            // groupBoxOutPut_MMS
            // 
            groupBoxOutPut_MMS.Controls.Add(dataGridViewNums_MMS);
            groupBoxOutPut_MMS.Location = new Point(12, 6);
            groupBoxOutPut_MMS.Name = "groupBoxOutPut_MMS";
            groupBoxOutPut_MMS.Size = new Size(262, 490);
            groupBoxOutPut_MMS.TabIndex = 0;
            groupBoxOutPut_MMS.TabStop = false;
            groupBoxOutPut_MMS.Text = "Вывод данных:";
            // 
            // dataGridViewNums_MMS
            // 
            dataGridViewNums_MMS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_MMS.ColumnHeadersVisible = false;
            dataGridViewNums_MMS.Location = new Point(6, 30);
            dataGridViewNums_MMS.Name = "dataGridViewNums_MMS";
            dataGridViewNums_MMS.RowHeadersVisible = false;
            dataGridViewNums_MMS.RowHeadersWidth = 62;
            dataGridViewNums_MMS.Size = new Size(250, 454);
            dataGridViewNums_MMS.TabIndex = 0;
            // 
            // panelFill_MMS
            // 
            panelFill_MMS.Controls.Add(chartDiag_MMS);
            panelFill_MMS.Dock = DockStyle.Fill;
            panelFill_MMS.Location = new Point(280, 138);
            panelFill_MMS.Name = "panelFill_MMS";
            panelFill_MMS.Size = new Size(966, 499);
            panelFill_MMS.TabIndex = 2;
            // 
            // chartDiag_MMS
            // 
            chartArea1.Name = "ChartArea1";
            chartDiag_MMS.ChartAreas.Add(chartArea1);
            chartDiag_MMS.Dock = DockStyle.Fill;
            chartDiag_MMS.Location = new Point(0, 0);
            chartDiag_MMS.Name = "chartDiag_MMS";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            chartDiag_MMS.Series.Add(series1);
            chartDiag_MMS.Size = new Size(966, 499);
            chartDiag_MMS.TabIndex = 0;
            chartDiag_MMS.Text = "chart1";
            // 
            // splitterWork_MMS
            // 
            splitterWork_MMS.Location = new Point(280, 138);
            splitterWork_MMS.Name = "splitterWork_MMS";
            splitterWork_MMS.Size = new Size(4, 499);
            splitterWork_MMS.TabIndex = 3;
            splitterWork_MMS.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1246, 637);
            Controls.Add(splitterWork_MMS);
            Controls.Add(panelFill_MMS);
            Controls.Add(panelLeft_MMS);
            Controls.Add(panelTop_MMS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 |  Вариант 13 | Малькова М. С.";
            panelTop_MMS.ResumeLayout(false);
            groupBoxTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.PerformLayout();
            panelLeft_MMS.ResumeLayout(false);
            groupBoxOutPut_MMS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_MMS).EndInit();
            panelFill_MMS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartDiag_MMS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_MMS;
        private GroupBox groupBoxTask_MMS;
        private Panel panelLeft_MMS;
        private Panel panelFill_MMS;
        private Splitter splitterWork_MMS;
        private Button buttonHelp_MMS;
        private Button buttonOpenFile_MMS;
        private Button buttonDone_MMS;
        private TextBox textBoxTask_MMS;
        private GroupBox groupBoxOutPut_MMS;
        private DataGridView dataGridViewNums_MMS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag_MMS;
    }
}
