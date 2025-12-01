namespace Tyuiu.MalkovaMS.Sprint6.Task0.V10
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
            textBoxResult_MMS = new TextBox();
            textBoxVarX_MMS = new TextBox();
            textBoxTask_MMS = new TextBox();
            pictureBoxFormula_MMS = new PictureBox();
            buttonHelp_MMS = new Button();
            buttonDone_MMS = new Button();
            labelTask_MMS = new Label();
            groupBoxInput_MMS = new GroupBox();
            labelX_MMS = new Label();
            groupBoxOutput_MMS = new GroupBox();
            labelResult_MMS = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_MMS).BeginInit();
            groupBoxInput_MMS.SuspendLayout();
            groupBoxOutput_MMS.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxResult_MMS
            // 
            textBoxResult_MMS.Location = new Point(24, 127);
            textBoxResult_MMS.Name = "textBoxResult_MMS";
            textBoxResult_MMS.ReadOnly = true;
            textBoxResult_MMS.Size = new Size(315, 31);
            textBoxResult_MMS.TabIndex = 0;
            // 
            // textBoxVarX_MMS
            // 
            textBoxVarX_MMS.Location = new Point(16, 127);
            textBoxVarX_MMS.Name = "textBoxVarX_MMS";
            textBoxVarX_MMS.Size = new Size(319, 31);
            textBoxVarX_MMS.TabIndex = 1;
            textBoxVarX_MMS.KeyPress += textBoxVarX_MMS_KeyPress;
            // 
            // textBoxTask_MMS
            // 
            textBoxTask_MMS.Location = new Point(24, 24);
            textBoxTask_MMS.Multiline = true;
            textBoxTask_MMS.Name = "textBoxTask_MMS";
            textBoxTask_MMS.ReadOnly = true;
            textBoxTask_MMS.Size = new Size(751, 160);
            textBoxTask_MMS.TabIndex = 2;
            textBoxTask_MMS.Text = "  \r\n  Вычислить выражение по формуле";
            // 
            // pictureBoxFormula_MMS
            // 
            pictureBoxFormula_MMS.Image = (Image)resources.GetObject("pictureBoxFormula_MMS.Image");
            pictureBoxFormula_MMS.Location = new Point(40, 96);
            pictureBoxFormula_MMS.Name = "pictureBoxFormula_MMS";
            pictureBoxFormula_MMS.Size = new Size(397, 46);
            pictureBoxFormula_MMS.TabIndex = 3;
            pictureBoxFormula_MMS.TabStop = false;
            // 
            // buttonHelp_MMS
            // 
            buttonHelp_MMS.FlatStyle = FlatStyle.Flat;
            buttonHelp_MMS.Location = new Point(568, 392);
            buttonHelp_MMS.Name = "buttonHelp_MMS";
            buttonHelp_MMS.Size = new Size(46, 46);
            buttonHelp_MMS.TabIndex = 4;
            buttonHelp_MMS.Text = "?";
            buttonHelp_MMS.UseVisualStyleBackColor = true;
            buttonHelp_MMS.Click += buttonhelp_MMS_Click;
            // 
            // buttonDone_MMS
            // 
            buttonDone_MMS.Location = new Point(620, 392);
            buttonDone_MMS.Name = "buttonDone_MMS";
            buttonDone_MMS.Size = new Size(155, 46);
            buttonDone_MMS.TabIndex = 5;
            buttonDone_MMS.Text = "Выполнить";
            buttonDone_MMS.UseVisualStyleBackColor = true;
            buttonDone_MMS.Click += buttonNamedOne_MMS_Click;
            // 
            // labelTask_MMS
            // 
            labelTask_MMS.AutoSize = true;
            labelTask_MMS.Location = new Point(40, 9);
            labelTask_MMS.Name = "labelTask_MMS";
            labelTask_MMS.Size = new Size(79, 25);
            labelTask_MMS.TabIndex = 6;
            labelTask_MMS.Text = "Условие";
            // 
            // groupBoxInput_MMS
            // 
            groupBoxInput_MMS.Controls.Add(labelX_MMS);
            groupBoxInput_MMS.Controls.Add(textBoxVarX_MMS);
            groupBoxInput_MMS.Location = new Point(24, 210);
            groupBoxInput_MMS.Name = "groupBoxInput_MMS";
            groupBoxInput_MMS.Size = new Size(362, 176);
            groupBoxInput_MMS.TabIndex = 7;
            groupBoxInput_MMS.TabStop = false;
            groupBoxInput_MMS.Text = "Ввод:";
            // 
            // labelX_MMS
            // 
            labelX_MMS.AutoSize = true;
            labelX_MMS.Location = new Point(16, 88);
            labelX_MMS.Name = "labelX_MMS";
            labelX_MMS.Size = new Size(134, 25);
            labelX_MMS.TabIndex = 2;
            labelX_MMS.Text = "Переменная Х:";
            // 
            // groupBoxOutput_MMS
            // 
            groupBoxOutput_MMS.Controls.Add(labelResult_MMS);
            groupBoxOutput_MMS.Controls.Add(textBoxResult_MMS);
            groupBoxOutput_MMS.Location = new Point(414, 210);
            groupBoxOutput_MMS.Name = "groupBoxOutput_MMS";
            groupBoxOutput_MMS.Size = new Size(361, 176);
            groupBoxOutput_MMS.TabIndex = 8;
            groupBoxOutput_MMS.TabStop = false;
            groupBoxOutput_MMS.Text = "Вывод:";
            // 
            // labelResult_MMS
            // 
            labelResult_MMS.AutoSize = true;
            labelResult_MMS.Location = new Point(24, 88);
            labelResult_MMS.Name = "labelResult_MMS";
            labelResult_MMS.Size = new Size(93, 25);
            labelResult_MMS.TabIndex = 9;
            labelResult_MMS.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxOutput_MMS);
            Controls.Add(groupBoxInput_MMS);
            Controls.Add(labelTask_MMS);
            Controls.Add(buttonDone_MMS);
            Controls.Add(buttonHelp_MMS);
            Controls.Add(pictureBoxFormula_MMS);
            Controls.Add(textBoxTask_MMS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 10 | Малькова М. С.";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_MMS).EndInit();
            groupBoxInput_MMS.ResumeLayout(false);
            groupBoxInput_MMS.PerformLayout();
            groupBoxOutput_MMS.ResumeLayout(false);
            groupBoxOutput_MMS.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxResult_MMS;
        private TextBox textBoxVarX_MMS;
        private TextBox textBoxTask_MMS;
        private PictureBox pictureBoxFormula_MMS;
        private Button buttonHelp_MMS;
        private Button buttonDone_MMS;
        private Label labelTask_MMS;
        private GroupBox groupBoxInput_MMS;
        private GroupBox groupBoxOutput_MMS;
        private Label labelX_MMS;
        private Label labelResult_MMS;
    }
}
