namespace Tyuiu.MalkovaMS.Sprint6.Task6.V8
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
            textBoxInfo_MMS = new TextBox();
            buttonOk_MMS = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_MMS).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAvatar_MMS
            // 
            pictureBoxAvatar_MMS.Image = (Image)resources.GetObject("pictureBoxAvatar_MMS.Image");
            pictureBoxAvatar_MMS.Location = new Point(26, 24);
            pictureBoxAvatar_MMS.Name = "pictureBoxAvatar_MMS";
            pictureBoxAvatar_MMS.Size = new Size(270, 282);
            pictureBoxAvatar_MMS.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAvatar_MMS.TabIndex = 0;
            pictureBoxAvatar_MMS.TabStop = false;
            // 
            // textBoxInfo_MMS
            // 
            textBoxInfo_MMS.BorderStyle = BorderStyle.None;
            textBoxInfo_MMS.Location = new Point(322, 24);
            textBoxInfo_MMS.Multiline = true;
            textBoxInfo_MMS.Name = "textBoxInfo_MMS";
            textBoxInfo_MMS.ReadOnly = true;
            textBoxInfo_MMS.Size = new Size(477, 243);
            textBoxInfo_MMS.TabIndex = 1;
            textBoxInfo_MMS.Text = resources.GetString("textBoxInfo_MMS.Text");
            // 
            // buttonOk_MMS
            // 
            buttonOk_MMS.Location = new Point(684, 290);
            buttonOk_MMS.Name = "buttonOk_MMS";
            buttonOk_MMS.Size = new Size(112, 34);
            buttonOk_MMS.TabIndex = 2;
            buttonOk_MMS.Text = "Ok";
            buttonOk_MMS.UseVisualStyleBackColor = true;
            buttonOk_MMS.Click += buttonOk_MMS_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(808, 336);
            Controls.Add(buttonOk_MMS);
            Controls.Add(textBoxInfo_MMS);
            Controls.Add(pictureBoxAvatar_MMS);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_MMS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxAvatar_MMS;
        private TextBox textBoxInfo_MMS;
        private Button buttonOk_MMS;
    }
}