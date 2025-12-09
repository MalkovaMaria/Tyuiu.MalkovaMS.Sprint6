namespace Tyuiu.MalkovaMS.Sprint6.Task7.V1
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBoxAvatar_MMS = new PictureBox();
            textBox1 = new TextBox();
            buttonOk_MMS = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_MMS).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAvatar_MMS
            // 
            pictureBoxAvatar_MMS.Image = (Image)resources.GetObject("pictureBoxAvatar_MMS.Image");
            pictureBoxAvatar_MMS.Location = new Point(12, 24);
            pictureBoxAvatar_MMS.Name = "pictureBoxAvatar_MMS";
            pictureBoxAvatar_MMS.Size = new Size(269, 306);
            pictureBoxAvatar_MMS.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxAvatar_MMS.TabIndex = 0;
            pictureBoxAvatar_MMS.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(297, 24);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(495, 254);
            textBox1.TabIndex = 1;
            textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // buttonOk_MMS
            // 
            buttonOk_MMS.BackColor = SystemColors.ButtonHighlight;
            buttonOk_MMS.Location = new Point(680, 296);
            buttonOk_MMS.Name = "buttonOk_MMS";
            buttonOk_MMS.Size = new Size(112, 34);
            buttonOk_MMS.TabIndex = 2;
            buttonOk_MMS.Text = "Ok";
            buttonOk_MMS.UseVisualStyleBackColor = false;
            buttonOk_MMS.Click += buttonOk_MMS_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 355);
            Controls.Add(buttonOk_MMS);
            Controls.Add(textBox1);
            Controls.Add(pictureBoxAvatar_MMS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_MMS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxAvatar_MMS;
        private TextBox textBox1;
        private Button buttonOk_MMS;
    }
}