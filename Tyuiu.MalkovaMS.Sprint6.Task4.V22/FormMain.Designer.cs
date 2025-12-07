namespace Tyuiu.MalkovaMS.Sprint6.Task4.V22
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            groupBoxTask_MMS = new GroupBox();
            textBoxTask_MMS = new TextBox();
            groupBoxOutPut_MMS = new GroupBox();
            textBoxStopStep_MMS = new TextBox();
            textBoxStartStep_MMS = new TextBox();
            labelStopValue_MMS = new Label();
            labelStartValue_MMS = new Label();
            groupBoxResult_MMS = new GroupBox();
            textBoxResult_MMS = new TextBox();
            buttonDone_MMS = new Button();
            buttonSave_MMS = new Button();
            buttonHelp_MMS = new Button();
            chartFunction_MMS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelTop_MMS = new Panel();
            panelLeft_MMS = new Panel();
            paneFill_MMS = new Panel();
            splitter1 = new Splitter();
            groupBoxTask_MMS.SuspendLayout();
            groupBoxOutPut_MMS.SuspendLayout();
            groupBoxResult_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MMS).BeginInit();
            panelTop_MMS.SuspendLayout();
            panelLeft_MMS.SuspendLayout();
            paneFill_MMS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_MMS
            // 
            groupBoxTask_MMS.Controls.Add(textBoxTask_MMS);
            groupBoxTask_MMS.Location = new Point(3, 3);
            groupBoxTask_MMS.Name = "groupBoxTask_MMS";
            groupBoxTask_MMS.Size = new Size(554, 150);
            groupBoxTask_MMS.TabIndex = 0;
            groupBoxTask_MMS.TabStop = false;
            groupBoxTask_MMS.Text = "Условие";
            // 
            // textBoxTask_MMS
            // 
            textBoxTask_MMS.BackColor = SystemColors.ControlLightLight;
            textBoxTask_MMS.Location = new Point(6, 30);
            textBoxTask_MMS.Multiline = true;
            textBoxTask_MMS.Name = "textBoxTask_MMS";
            textBoxTask_MMS.Size = new Size(542, 106);
            textBoxTask_MMS.TabIndex = 2;
            textBoxTask_MMS.Text = resources.GetString("textBoxTask_MMS.Text");
            // 
            // groupBoxOutPut_MMS
            // 
            groupBoxOutPut_MMS.Controls.Add(textBoxStopStep_MMS);
            groupBoxOutPut_MMS.Controls.Add(textBoxStartStep_MMS);
            groupBoxOutPut_MMS.Controls.Add(labelStopValue_MMS);
            groupBoxOutPut_MMS.Controls.Add(labelStartValue_MMS);
            groupBoxOutPut_MMS.Location = new Point(563, 3);
            groupBoxOutPut_MMS.Name = "groupBoxOutPut_MMS";
            groupBoxOutPut_MMS.Size = new Size(289, 150);
            groupBoxOutPut_MMS.TabIndex = 1;
            groupBoxOutPut_MMS.TabStop = false;
            groupBoxOutPut_MMS.Text = "Ввод данных";
            // 
            // textBoxStopStep_MMS
            // 
            textBoxStopStep_MMS.Location = new Point(161, 84);
            textBoxStopStep_MMS.Name = "textBoxStopStep_MMS";
            textBoxStopStep_MMS.Size = new Size(122, 31);
            textBoxStopStep_MMS.TabIndex = 3;
            // 
            // textBoxStartStep_MMS
            // 
            textBoxStartStep_MMS.Location = new Point(6, 84);
            textBoxStartStep_MMS.Name = "textBoxStartStep_MMS";
            textBoxStartStep_MMS.Size = new Size(122, 31);
            textBoxStartStep_MMS.TabIndex = 2;
            // 
            // labelStopValue_MMS
            // 
            labelStopValue_MMS.AutoSize = true;
            labelStopValue_MMS.Location = new Point(161, 56);
            labelStopValue_MMS.Name = "labelStopValue_MMS";
            labelStopValue_MMS.Size = new Size(111, 25);
            labelStopValue_MMS.TabIndex = 1;
            labelStopValue_MMS.Text = "Конец шага:";
            // 
            // labelStartValue_MMS
            // 
            labelStartValue_MMS.AutoSize = true;
            labelStartValue_MMS.Location = new Point(6, 56);
            labelStartValue_MMS.Name = "labelStartValue_MMS";
            labelStartValue_MMS.Size = new Size(105, 25);
            labelStartValue_MMS.TabIndex = 0;
            labelStartValue_MMS.Text = "Старт шага:";
            // 
            // groupBoxResult_MMS
            // 
            groupBoxResult_MMS.Controls.Add(textBoxResult_MMS);
            groupBoxResult_MMS.Dock = DockStyle.Fill;
            groupBoxResult_MMS.Location = new Point(3, 3);
            groupBoxResult_MMS.Name = "groupBoxResult_MMS";
            groupBoxResult_MMS.Size = new Size(283, 425);
            groupBoxResult_MMS.TabIndex = 2;
            groupBoxResult_MMS.TabStop = false;
            groupBoxResult_MMS.Text = "Вывод:";
            // 
            // textBoxResult_MMS
            // 
            textBoxResult_MMS.Dock = DockStyle.Fill;
            textBoxResult_MMS.Location = new Point(3, 27);
            textBoxResult_MMS.Multiline = true;
            textBoxResult_MMS.Name = "textBoxResult_MMS";
            textBoxResult_MMS.ScrollBars = ScrollBars.Vertical;
            textBoxResult_MMS.Size = new Size(277, 395);
            textBoxResult_MMS.TabIndex = 6;
            // 
            // buttonDone_MMS
            // 
            buttonDone_MMS.Location = new Point(855, 3);
            buttonDone_MMS.Name = "buttonDone_MMS";
            buttonDone_MMS.Size = new Size(132, 150);
            buttonDone_MMS.TabIndex = 3;
            buttonDone_MMS.Text = "Выполнить";
            buttonDone_MMS.UseVisualStyleBackColor = true;
            buttonDone_MMS.Click += buttonDone_MMS_Click;
            // 
            // buttonSave_MMS
            // 
            buttonSave_MMS.Location = new Point(993, 3);
            buttonSave_MMS.Name = "buttonSave_MMS";
            buttonSave_MMS.RightToLeft = RightToLeft.Yes;
            buttonSave_MMS.Size = new Size(134, 150);
            buttonSave_MMS.TabIndex = 4;
            buttonSave_MMS.Text = "Сохранить";
            buttonSave_MMS.UseVisualStyleBackColor = true;
            buttonSave_MMS.Click += buttonSave_MMS_Click;
            // 
            // buttonHelp_MMS
            // 
            buttonHelp_MMS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_MMS.Location = new Point(1133, 3);
            buttonHelp_MMS.Name = "buttonHelp_MMS";
            buttonHelp_MMS.Size = new Size(123, 150);
            buttonHelp_MMS.TabIndex = 5;
            buttonHelp_MMS.Text = "Справка";
            buttonHelp_MMS.UseVisualStyleBackColor = true;
            buttonHelp_MMS.Click += buttonHelp_MMS_Click;
            // 
            // chartFunction_MMS
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_MMS.ChartAreas.Add(chartArea1);
            chartFunction_MMS.Dock = DockStyle.Fill;
            chartFunction_MMS.Location = new Point(0, 0);
            chartFunction_MMS.Name = "chartFunction_MMS";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Name = "Series1";
            chartFunction_MMS.Series.Add(series1);
            chartFunction_MMS.Size = new Size(979, 431);
            chartFunction_MMS.TabIndex = 6;
            chartFunction_MMS.Text = "График функции";
            title1.BorderWidth = 3;
            title1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            title1.ForeColor = Color.LightCoral;
            title1.Name = "Title1";
            title1.Text = "График функции F(x) = sin(x) + cos(2x)/2 - 1.5x";
            chartFunction_MMS.Titles.Add(title1);
            // 
            // panelTop_MMS
            // 
            panelTop_MMS.BackColor = Color.MistyRose;
            panelTop_MMS.Controls.Add(groupBoxTask_MMS);
            panelTop_MMS.Controls.Add(groupBoxOutPut_MMS);
            panelTop_MMS.Controls.Add(buttonHelp_MMS);
            panelTop_MMS.Controls.Add(buttonSave_MMS);
            panelTop_MMS.Controls.Add(buttonDone_MMS);
            panelTop_MMS.Dock = DockStyle.Top;
            panelTop_MMS.Location = new Point(0, 0);
            panelTop_MMS.Name = "panelTop_MMS";
            panelTop_MMS.Size = new Size(1268, 159);
            panelTop_MMS.TabIndex = 7;
            // 
            // panelLeft_MMS
            // 
            panelLeft_MMS.BackColor = Color.LightCoral;
            panelLeft_MMS.Controls.Add(groupBoxResult_MMS);
            panelLeft_MMS.Dock = DockStyle.Left;
            panelLeft_MMS.Location = new Point(0, 159);
            panelLeft_MMS.Name = "panelLeft_MMS";
            panelLeft_MMS.Padding = new Padding(3);
            panelLeft_MMS.Size = new Size(289, 431);
            panelLeft_MMS.TabIndex = 8;
            // 
            // paneFill_MMS
            // 
            paneFill_MMS.BackColor = Color.LightSalmon;
            paneFill_MMS.Controls.Add(chartFunction_MMS);
            paneFill_MMS.Dock = DockStyle.Fill;
            paneFill_MMS.Location = new Point(289, 159);
            paneFill_MMS.Name = "paneFill_MMS";
            paneFill_MMS.Size = new Size(979, 431);
            paneFill_MMS.TabIndex = 9;
            // 
            // splitter1
            // 
            splitter1.Location = new Point(289, 159);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(4, 431);
            splitter1.TabIndex = 10;
            splitter1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1268, 590);
            Controls.Add(splitter1);
            Controls.Add(paneFill_MMS);
            Controls.Add(panelLeft_MMS);
            Controls.Add(panelTop_MMS);
            MinimumSize = new Size(1290, 646);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 22 | Малькова М. С.";
            groupBoxTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.PerformLayout();
            groupBoxOutPut_MMS.ResumeLayout(false);
            groupBoxOutPut_MMS.PerformLayout();
            groupBoxResult_MMS.ResumeLayout(false);
            groupBoxResult_MMS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MMS).EndInit();
            panelTop_MMS.ResumeLayout(false);
            panelLeft_MMS.ResumeLayout(false);
            paneFill_MMS.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_MMS;
        private GroupBox groupBoxOutPut_MMS;
        private TextBox textBoxTask_MMS;
        private Label labelStopValue_MMS;
        private Label labelStartValue_MMS;
        private TextBox textBoxStartStep_MMS;
        private TextBox textBoxStopStep_MMS;
        private GroupBox groupBoxResult_MMS;
        private TextBox textBoxResult_MMS;
        private Button buttonDone_MMS;
        private Button buttonSave_MMS;
        private Button buttonHelp_MMS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_MMS;
        private Panel panelTop_MMS;
        private Panel panelLeft_MMS;
        private Panel paneFill_MMS;
        private Splitter splitter1;
    }
}
