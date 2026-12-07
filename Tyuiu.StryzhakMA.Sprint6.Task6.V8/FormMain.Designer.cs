namespace Tyuiu.StryzhakMA.Sprint6.Task6.V8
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
            groupBox1 = new GroupBox();
            buttonInfo_SMA = new Button();
            buttonDone_SMA = new Button();
            buttonLoadFile_SMA = new Button();
            groupBox2 = new GroupBox();
            textBoxIn_SMA = new TextBox();
            groupBox3 = new GroupBox();
            textBoxOut_SMA = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(buttonInfo_SMA);
            groupBox1.Controls.Add(buttonDone_SMA);
            groupBox1.Controls.Add(buttonLoadFile_SMA);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(914, 203);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // buttonInfo_SMA
            // 
            buttonInfo_SMA.BackColor = Color.FromArgb(255, 255, 192);
            buttonInfo_SMA.Location = new Point(248, 161);
            buttonInfo_SMA.Name = "buttonInfo_SMA";
            buttonInfo_SMA.Size = new Size(58, 42);
            buttonInfo_SMA.TabIndex = 2;
            buttonInfo_SMA.Text = "?";
            buttonInfo_SMA.UseVisualStyleBackColor = false;
            buttonInfo_SMA.Click += buttonInfo_SMA_Click;
            // 
            // buttonDone_SMA
            // 
            buttonDone_SMA.BackColor = Color.FromArgb(192, 255, 192);
            buttonDone_SMA.Location = new Point(130, 113);
            buttonDone_SMA.Name = "buttonDone_SMA";
            buttonDone_SMA.Size = new Size(112, 90);
            buttonDone_SMA.TabIndex = 1;
            buttonDone_SMA.Text = "Выполнить";
            buttonDone_SMA.UseVisualStyleBackColor = false;
            buttonDone_SMA.Click += buttonDone_SMA_Click;
            // 
            // buttonLoadFile_SMA
            // 
            buttonLoadFile_SMA.BackColor = SystemColors.ActiveCaption;
            buttonLoadFile_SMA.Location = new Point(12, 113);
            buttonLoadFile_SMA.Name = "buttonLoadFile_SMA";
            buttonLoadFile_SMA.Size = new Size(112, 90);
            buttonLoadFile_SMA.TabIndex = 0;
            buttonLoadFile_SMA.Text = "Загрузить";
            buttonLoadFile_SMA.UseVisualStyleBackColor = false;
            buttonLoadFile_SMA.Click += buttonLoadFile_SMA_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxIn_SMA);
            groupBox2.Location = new Point(0, 203);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(442, 322);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных:";
            // 
            // textBoxIn_SMA
            // 
            textBoxIn_SMA.Location = new Point(3, 30);
            textBoxIn_SMA.Multiline = true;
            textBoxIn_SMA.Name = "textBoxIn_SMA";
            textBoxIn_SMA.ScrollBars = ScrollBars.Vertical;
            textBoxIn_SMA.Size = new Size(439, 350);
            textBoxIn_SMA.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxOut_SMA);
            groupBox3.Location = new Point(448, 203);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(466, 322);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных:";
            // 
            // textBoxOut_SMA
            // 
            textBoxOut_SMA.Location = new Point(3, 30);
            textBoxOut_SMA.Multiline = true;
            textBoxOut_SMA.Name = "textBoxOut_SMA";
            textBoxOut_SMA.ScrollBars = ScrollBars.Vertical;
            textBoxOut_SMA.Size = new Size(457, 350);
            textBoxOut_SMA.TabIndex = 0;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._2026_12_08_01_16_35;
            pictureBox1.Location = new Point(12, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(857, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 523);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button buttonInfo_SMA;
        private Button buttonDone_SMA;
        private Button buttonLoadFile_SMA;
        private TextBox textBoxIn_SMA;
        private GroupBox groupBox3;
        private TextBox textBoxOut_SMA;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureBox1;
    }
}
