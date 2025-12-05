namespace Tyuiu.MalkovaMS.Sprint6.Task2.V17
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
            groupBoxTask_MMS = new GroupBox();
            pictureBoxFunction_MMS = new PictureBox();
            textBoxTask_MMS = new TextBox();
            groupBoxInput_MMS = new GroupBox();
            labelStop_MMS = new Label();
            labelStart_MMS = new Label();
            textBoxStopStep_MMS = new TextBox();
            textBoxStartStep_MMS = new TextBox();
            buttonHelp_MMS = new Button();
            buttonDone_MMS = new Button();
            groupBoxOutput_MMS = new GroupBox();
            chartFunction_MMS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewFunction_MMS = new DataGridView();
            labelResult_MMS = new Label();
            X = new DataGridViewTextBoxColumn();
            Y = new DataGridViewTextBoxColumn();
            groupBoxTask_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFunction_MMS).BeginInit();
            groupBoxInput_MMS.SuspendLayout();
            groupBoxOutput_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MMS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_MMS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_MMS
            // 
            groupBoxTask_MMS.Controls.Add(pictureBoxFunction_MMS);
            groupBoxTask_MMS.Controls.Add(textBoxTask_MMS);
            groupBoxTask_MMS.Location = new Point(12, 21);
            groupBoxTask_MMS.Name = "groupBoxTask_MMS";
            groupBoxTask_MMS.Size = new Size(598, 309);
            groupBoxTask_MMS.TabIndex = 0;
            groupBoxTask_MMS.TabStop = false;
            groupBoxTask_MMS.Text = "Условие";
            // 
            // pictureBoxFunction_MMS
            // 
            pictureBoxFunction_MMS.Image = (Image)resources.GetObject("pictureBoxFunction_MMS.Image");
            pictureBoxFunction_MMS.Location = new Point(6, 109);
            pictureBoxFunction_MMS.Name = "pictureBoxFunction_MMS";
            pictureBoxFunction_MMS.Size = new Size(483, 58);
            pictureBoxFunction_MMS.TabIndex = 5;
            pictureBoxFunction_MMS.TabStop = false;
            // 
            // textBoxTask_MMS
            // 
            textBoxTask_MMS.BackColor = SystemColors.ButtonFace;
            textBoxTask_MMS.BorderStyle = BorderStyle.None;
            textBoxTask_MMS.Location = new Point(6, 30);
            textBoxTask_MMS.Multiline = true;
            textBoxTask_MMS.Name = "textBoxTask_MMS";
            textBoxTask_MMS.ReadOnly = true;
            textBoxTask_MMS.Size = new Size(553, 108);
            textBoxTask_MMS.TabIndex = 0;
            textBoxTask_MMS.Text = "Протабулировать функцию на заданном диапазоне. \r\nРезультат вывести в DataGridView и построить график функции.";
            // 
            // groupBoxInput_MMS
            // 
            groupBoxInput_MMS.Controls.Add(labelStop_MMS);
            groupBoxInput_MMS.Controls.Add(labelStart_MMS);
            groupBoxInput_MMS.Controls.Add(textBoxStopStep_MMS);
            groupBoxInput_MMS.Controls.Add(textBoxStartStep_MMS);
            groupBoxInput_MMS.Location = new Point(12, 336);
            groupBoxInput_MMS.Name = "groupBoxInput_MMS";
            groupBoxInput_MMS.Size = new Size(336, 102);
            groupBoxInput_MMS.TabIndex = 1;
            groupBoxInput_MMS.TabStop = false;
            groupBoxInput_MMS.Text = "Ввод данных";
            // 
            // labelStop_MMS
            // 
            labelStop_MMS.AutoSize = true;
            labelStop_MMS.Location = new Point(176, 37);
            labelStop_MMS.Name = "labelStop_MMS";
            labelStop_MMS.Size = new Size(111, 25);
            labelStop_MMS.TabIndex = 4;
            labelStop_MMS.Text = "Конец шага:";
            // 
            // labelStart_MMS
            // 
            labelStart_MMS.AutoSize = true;
            labelStart_MMS.Location = new Point(6, 37);
            labelStart_MMS.Name = "labelStart_MMS";
            labelStart_MMS.Size = new Size(105, 25);
            labelStart_MMS.TabIndex = 2;
            labelStart_MMS.Text = "Старт шага:";
            // 
            // textBoxStopStep_MMS
            // 
            textBoxStopStep_MMS.Location = new Point(176, 65);
            textBoxStopStep_MMS.Name = "textBoxStopStep_MMS";
            textBoxStopStep_MMS.Size = new Size(150, 31);
            textBoxStopStep_MMS.TabIndex = 3;
            // 
            // textBoxStartStep_MMS
            // 
            textBoxStartStep_MMS.Location = new Point(6, 65);
            textBoxStartStep_MMS.Name = "textBoxStartStep_MMS";
            textBoxStartStep_MMS.Size = new Size(150, 31);
            textBoxStartStep_MMS.TabIndex = 2;
            // 
            // buttonHelp_MMS
            // 
            buttonHelp_MMS.BackColor = SystemColors.ActiveCaption;
            buttonHelp_MMS.Location = new Point(354, 346);
            buttonHelp_MMS.Name = "buttonHelp_MMS";
            buttonHelp_MMS.Size = new Size(92, 92);
            buttonHelp_MMS.TabIndex = 2;
            buttonHelp_MMS.Text = "Справка";
            buttonHelp_MMS.UseVisualStyleBackColor = false;
            buttonHelp_MMS.Click += buttonhelp_MMS_Click;
            // 
            // buttonDone_MMS
            // 
            buttonDone_MMS.BackColor = Color.SpringGreen;
            buttonDone_MMS.Location = new Point(452, 346);
            buttonDone_MMS.Name = "buttonDone_MMS";
            buttonDone_MMS.Size = new Size(158, 92);
            buttonDone_MMS.TabIndex = 3;
            buttonDone_MMS.Text = "Выполнить";
            buttonDone_MMS.UseVisualStyleBackColor = false;
            buttonDone_MMS.Click += buttonDone_Click;
            buttonDone_MMS.MouseDown += buttonDone_MMS_MouseDown;
            buttonDone_MMS.MouseEnter += buttonDone_MMS_MouseEnter;
            buttonDone_MMS.MouseLeave += buttonDone_MMS_MouseLeave;
            // 
            // groupBoxOutput_MMS
            // 
            groupBoxOutput_MMS.Controls.Add(chartFunction_MMS);
            groupBoxOutput_MMS.Controls.Add(dataGridViewFunction_MMS);
            groupBoxOutput_MMS.Controls.Add(labelResult_MMS);
            groupBoxOutput_MMS.Location = new Point(616, 21);
            groupBoxOutput_MMS.Name = "groupBoxOutput_MMS";
            groupBoxOutput_MMS.Size = new Size(687, 411);
            groupBoxOutput_MMS.TabIndex = 4;
            groupBoxOutput_MMS.TabStop = false;
            groupBoxOutput_MMS.Text = "Вывод данных";
            // 
            // chartFunction_MMS
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_MMS.ChartAreas.Add(chartArea1);
            chartFunction_MMS.Location = new Point(231, 20);
            chartFunction_MMS.Name = "chartFunction_MMS";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsVisibleInLegend = false;
            series1.Name = "Series1";
            chartFunction_MMS.Series.Add(series1);
            chartFunction_MMS.Size = new Size(450, 385);
            chartFunction_MMS.TabIndex = 2;
            // 
            // dataGridViewFunction_MMS
            // 
            dataGridViewFunction_MMS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_MMS.Columns.AddRange(new DataGridViewColumn[] { X, Y });
            dataGridViewFunction_MMS.Location = new Point(6, 58);
            dataGridViewFunction_MMS.Name = "dataGridViewFunction_MMS";
            dataGridViewFunction_MMS.RowHeadersVisible = false;
            dataGridViewFunction_MMS.RowHeadersWidth = 62;
            dataGridViewFunction_MMS.Size = new Size(205, 347);
            dataGridViewFunction_MMS.TabIndex = 1;
            // 
            // labelResult_MMS
            // 
            labelResult_MMS.AutoSize = true;
            labelResult_MMS.Location = new Point(6, 30);
            labelResult_MMS.Name = "labelResult_MMS";
            labelResult_MMS.Size = new Size(93, 25);
            labelResult_MMS.TabIndex = 0;
            labelResult_MMS.Text = "Результат:";
            // 
            // X
            // 
            X.HeaderText = "X";
            X.MinimumWidth = 8;
            X.Name = "X";
            X.Width = 75;
            // 
            // Y
            // 
            Y.HeaderText = "F(X)";
            Y.MinimumWidth = 8;
            Y.Name = "Y";
            Y.Width = 75;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1315, 450);
            Controls.Add(groupBoxOutput_MMS);
            Controls.Add(buttonDone_MMS);
            Controls.Add(buttonHelp_MMS);
            Controls.Add(groupBoxInput_MMS);
            Controls.Add(groupBoxTask_MMS);
            MaximizeBox = false;
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 17 | Малькова М. С.";
            groupBoxTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFunction_MMS).EndInit();
            groupBoxInput_MMS.ResumeLayout(false);
            groupBoxInput_MMS.PerformLayout();
            groupBoxOutput_MMS.ResumeLayout(false);
            groupBoxOutput_MMS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MMS).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_MMS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_MMS;
        private TextBox textBoxTask_MMS;
        private GroupBox groupBoxInput_MMS;
        private TextBox textBoxStopStep_MMS;
        private TextBox textBoxStartStep_MMS;
        private Label labelStop_MMS;
        private Label labelStart_MMS;
        private Button buttonHelp_MMS;
        private Button buttonDone_MMS;
        private GroupBox groupBoxOutput_MMS;
        private Label labelResult_MMS;
        private PictureBox pictureBoxFunction_MMS;
        private DataGridView dataGridViewFunction_MMS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_MMS;
        private DataGridViewTextBoxColumn X;
        private DataGridViewTextBoxColumn Y;
    }
}
