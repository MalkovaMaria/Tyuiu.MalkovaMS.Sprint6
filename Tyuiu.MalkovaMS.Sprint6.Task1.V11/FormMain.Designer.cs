namespace Tyuiu.MalkovaMS.Sprint6.Task1.V11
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
            textBox1 = new TextBox();
            groupBoxResult_MMS = new GroupBox();
            textBoxResult_MMS = new TextBox();
            labelResult_MMS = new Label();
            groupBoxInput_MMS = new GroupBox();
            textBoxStopStep_MMS = new TextBox();
            textBoxStartStep_MMS = new TextBox();
            labelEnd_MMS = new Label();
            labelStart_MMS = new Label();
            buttonHelp_MMS = new Button();
            buttonDone_MMS = new Button();
            groupBoxTask_MMS.SuspendLayout();
            groupBoxResult_MMS.SuspendLayout();
            groupBoxInput_MMS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_MMS
            // 
            groupBoxTask_MMS.Controls.Add(textBox1);
            groupBoxTask_MMS.Location = new Point(12, 23);
            groupBoxTask_MMS.Name = "groupBoxTask_MMS";
            groupBoxTask_MMS.Size = new Size(695, 317);
            groupBoxTask_MMS.TabIndex = 0;
            groupBoxTask_MMS.TabStop = false;
            groupBoxTask_MMS.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ButtonFace;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(6, 30);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(484, 103);
            textBox1.TabIndex = 1;
            textBox1.Text = "Протабулировать функцию на заданном диапазоне. \r\nРезультат вывести в виде таблицы.";
            // 
            // groupBoxResult_MMS
            // 
            groupBoxResult_MMS.Controls.Add(textBoxResult_MMS);
            groupBoxResult_MMS.Controls.Add(labelResult_MMS);
            groupBoxResult_MMS.Location = new Point(716, 23);
            groupBoxResult_MMS.Name = "groupBoxResult_MMS";
            groupBoxResult_MMS.Size = new Size(312, 421);
            groupBoxResult_MMS.TabIndex = 1;
            groupBoxResult_MMS.TabStop = false;
            groupBoxResult_MMS.Text = "Вывод данных";
            // 
            // textBoxResult_MMS
            // 
            textBoxResult_MMS.Font = new Font("Consolas", 9F);
            textBoxResult_MMS.Location = new Point(6, 55);
            textBoxResult_MMS.Multiline = true;
            textBoxResult_MMS.Name = "textBoxResult_MMS";
            textBoxResult_MMS.ReadOnly = true;
            textBoxResult_MMS.ScrollBars = ScrollBars.Vertical;
            textBoxResult_MMS.Size = new Size(300, 354);
            textBoxResult_MMS.TabIndex = 2;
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
            // groupBoxInput_MMS
            // 
            groupBoxInput_MMS.Controls.Add(textBoxStopStep_MMS);
            groupBoxInput_MMS.Controls.Add(textBoxStartStep_MMS);
            groupBoxInput_MMS.Controls.Add(labelEnd_MMS);
            groupBoxInput_MMS.Controls.Add(labelStart_MMS);
            groupBoxInput_MMS.Location = new Point(12, 346);
            groupBoxInput_MMS.Name = "groupBoxInput_MMS";
            groupBoxInput_MMS.Size = new Size(408, 98);
            groupBoxInput_MMS.TabIndex = 2;
            groupBoxInput_MMS.TabStop = false;
            groupBoxInput_MMS.Text = "Ввод даных";
            // 
            // textBoxStopStep_MMS
            // 
            textBoxStopStep_MMS.Location = new Point(211, 55);
            textBoxStopStep_MMS.Name = "textBoxStopStep_MMS";
            textBoxStopStep_MMS.Size = new Size(191, 31);
            textBoxStopStep_MMS.TabIndex = 5;
            // 
            // textBoxStartStep_MMS
            // 
            textBoxStartStep_MMS.Location = new Point(6, 55);
            textBoxStartStep_MMS.Name = "textBoxStartStep_MMS";
            textBoxStartStep_MMS.Size = new Size(191, 31);
            textBoxStartStep_MMS.TabIndex = 3;
            // 
            // labelEnd_MMS
            // 
            labelEnd_MMS.AutoSize = true;
            labelEnd_MMS.Location = new Point(211, 27);
            labelEnd_MMS.Name = "labelEnd_MMS";
            labelEnd_MMS.Size = new Size(111, 25);
            labelEnd_MMS.TabIndex = 4;
            labelEnd_MMS.Text = "Конец шага:";
            // 
            // labelStart_MMS
            // 
            labelStart_MMS.AutoSize = true;
            labelStart_MMS.Location = new Point(6, 27);
            labelStart_MMS.Name = "labelStart_MMS";
            labelStart_MMS.Size = new Size(105, 25);
            labelStart_MMS.TabIndex = 3;
            labelStart_MMS.Text = "Старт шага:";
            // 
            // buttonHelp_MMS
            // 
            buttonHelp_MMS.BackColor = Color.MediumTurquoise;
            buttonHelp_MMS.Location = new Point(426, 346);
            buttonHelp_MMS.Name = "buttonHelp_MMS";
            buttonHelp_MMS.Size = new Size(96, 98);
            buttonHelp_MMS.TabIndex = 3;
            buttonHelp_MMS.Text = "Справка";
            buttonHelp_MMS.UseVisualStyleBackColor = false;
            buttonHelp_MMS.Click += buttonhelp_MMS_Click;
            // 
            // buttonDone_MMS
            // 
            buttonDone_MMS.BackColor = Color.Lime;
            buttonDone_MMS.Location = new Point(528, 346);
            buttonDone_MMS.Name = "buttonDone_MMS";
            buttonDone_MMS.Size = new Size(179, 98);
            buttonDone_MMS.TabIndex = 4;
            buttonDone_MMS.Text = "Выполнить";
            buttonDone_MMS.UseVisualStyleBackColor = false;
            buttonDone_MMS.Click += buttonDone_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 456);
            Controls.Add(buttonDone_MMS);
            Controls.Add(buttonHelp_MMS);
            Controls.Add(groupBoxInput_MMS);
            Controls.Add(groupBoxResult_MMS);
            Controls.Add(groupBoxTask_MMS);
            MaximizeBox = false;
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 11 | Малькова М. С.";
            groupBoxTask_MMS.ResumeLayout(false);
            groupBoxTask_MMS.PerformLayout();
            groupBoxResult_MMS.ResumeLayout(false);
            groupBoxResult_MMS.PerformLayout();
            groupBoxInput_MMS.ResumeLayout(false);
            groupBoxInput_MMS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_MMS;
        private TextBox textBox1;
        private GroupBox groupBoxResult_MMS;
        private TextBox textBoxResult_MMS;
        private Label labelResult_MMS;
        private GroupBox groupBoxInput_MMS;
        private Label labelEnd_MMS;
        private Label labelStart_MMS;
        private TextBox textBoxStopStep_MMS;
        private TextBox textBoxStartStep_MMS;
        private Button buttonHelp_MMS;
        private Button buttonDone_MMS;
    }
}
