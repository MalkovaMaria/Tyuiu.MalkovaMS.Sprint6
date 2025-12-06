namespace Tyuiu.MalkovaMS.Sprint6.Task3.V5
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
            groupBoxTask_MMS = new GroupBox();
            dataGridViewMatrix_MMS = new DataGridView();
            textBoxTask_MMS = new TextBox();
            groupBoxResult_MMS = new GroupBox();
            dataGridViewResult_MMS = new DataGridView();
            labelResult_MMS = new Label();
            buttonHelp_MMS = new Button();
            buttonDone_MMS = new Button();
            groupBoxTask_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_MMS).BeginInit();
            groupBoxResult_MMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_MMS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_MMS
            // 
            groupBoxTask_MMS.Controls.Add(dataGridViewMatrix_MMS);
            groupBoxTask_MMS.Controls.Add(textBoxTask_MMS);
            groupBoxTask_MMS.Location = new Point(12, 12);
            groupBoxTask_MMS.Name = "groupBoxTask_MMS";
            groupBoxTask_MMS.Size = new Size(739, 423);
            groupBoxTask_MMS.TabIndex = 0;
            groupBoxTask_MMS.TabStop = false;
            groupBoxTask_MMS.Text = "Условие";
            // 
            // dataGridViewMatrix_MMS
            // 
            dataGridViewMatrix_MMS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_MMS.ColumnHeadersVisible = false;
            dataGridViewMatrix_MMS.Location = new Point(358, 55);
            dataGridViewMatrix_MMS.Name = "dataGridViewMatrix_MMS";
            dataGridViewMatrix_MMS.RowHeadersVisible = false;
            dataGridViewMatrix_MMS.RowHeadersWidth = 62;
            dataGridViewMatrix_MMS.Size = new Size(360, 292);
            dataGridViewMatrix_MMS.TabIndex = 1;
            // 
            // textBoxTask_MMS
            // 
            textBoxTask_MMS.BackColor = SystemColors.Menu;
            textBoxTask_MMS.BorderStyle = BorderStyle.None;
            textBoxTask_MMS.Location = new Point(6, 39);
            textBoxTask_MMS.Multiline = true;
            textBoxTask_MMS.Name = "textBoxTask_MMS";
            textBoxTask_MMS.Size = new Size(358, 266);
            textBoxTask_MMS.TabIndex = 0;
            textBoxTask_MMS.Text = "Дан массив 5 на 5 элементов. Выполнить\r\nсортировку по возрастанию в третьем столбце.\r\n\r\n30 -20   7   -8   9\r\n32  17 -14  -7  33\r\n19 -19 -13 14 -29\r\n11  30   -1  26   6\r\n30 -15 -20  -5  15";
            // 
            // groupBoxResult_MMS
            // 
            groupBoxResult_MMS.Controls.Add(dataGridViewResult_MMS);
            groupBoxResult_MMS.Controls.Add(labelResult_MMS);
            groupBoxResult_MMS.Location = new Point(757, 12);
            groupBoxResult_MMS.Name = "groupBoxResult_MMS";
            groupBoxResult_MMS.Size = new Size(435, 366);
            groupBoxResult_MMS.TabIndex = 1;
            groupBoxResult_MMS.TabStop = false;
            groupBoxResult_MMS.Text = "Вывод данных";
            // 
            // dataGridViewResult_MMS
            // 
            dataGridViewResult_MMS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_MMS.ColumnHeadersVisible = false;
            dataGridViewResult_MMS.Location = new Point(16, 55);
            dataGridViewResult_MMS.Name = "dataGridViewResult_MMS";
            dataGridViewResult_MMS.RowHeadersVisible = false;
            dataGridViewResult_MMS.RowHeadersWidth = 62;
            dataGridViewResult_MMS.Size = new Size(397, 292);
            dataGridViewResult_MMS.TabIndex = 2;
            // 
            // labelResult_MMS
            // 
            labelResult_MMS.AutoSize = true;
            labelResult_MMS.Location = new Point(6, 27);
            labelResult_MMS.Name = "labelResult_MMS";
            labelResult_MMS.Size = new Size(93, 25);
            labelResult_MMS.TabIndex = 0;
            labelResult_MMS.Text = "Результат:";
            // 
            // buttonHelp_MMS
            // 
            buttonHelp_MMS.Location = new Point(757, 384);
            buttonHelp_MMS.Name = "buttonHelp_MMS";
            buttonHelp_MMS.Size = new Size(167, 51);
            buttonHelp_MMS.TabIndex = 1;
            buttonHelp_MMS.Text = "?";
            buttonHelp_MMS.UseVisualStyleBackColor = true;
            // 
            // buttonDone_MMS
            // 
            buttonDone_MMS.Location = new Point(930, 384);
            buttonDone_MMS.Name = "buttonDone_MMS";
            buttonDone_MMS.Size = new Size(262, 51);
            buttonDone_MMS.TabIndex = 2;
            buttonDone_MMS.Text = "Выполнить";
            buttonDone_MMS.UseVisualStyleBackColor = true;
            buttonDone_MMS.Click += buttonDone_MMS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 447);
            Controls.Add(buttonDone_MMS);
            Controls.Add(buttonHelp_MMS);
            Controls.Add(groupBoxResult_MMS);
            Controls.Add(groupBoxTask_MMS);
            MaximizeBox = false;
            Name = "FormMain";
            Text = "Спринт 6 | Таск 3 | Вариант 5 | Малькова М. С.";
            Load += FormMain_Load;
            Click += buttonhelp_MMS_Click;
            groupBoxTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_MMS).EndInit();
            groupBoxResult_MMS.ResumeLayout(false);
            groupBoxResult_MMS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_MMS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_MMS;
        private TextBox textBoxTask_MMS;
        private GroupBox groupBoxResult_MMS;
        private Label labelResult_MMS;
        private Button buttonHelp_MMS;
        private Button buttonDone_MMS;
        private DataGridView dataGridViewMatrix_MMS;
        private DataGridView dataGridViewResult_MMS;
    }
}
