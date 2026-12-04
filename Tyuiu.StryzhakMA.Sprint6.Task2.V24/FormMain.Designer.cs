namespace Tyuiu.StryzhakMA.Sprint6.Task2.V24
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
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            label2 = new Label();
            label3 = new Label();
            textBoxStartStep_SMA = new TextBox();
            textBoxStopStep_SMA = new TextBox();
            label4 = new Label();
            dataGridViewResult_SMA = new DataGridView();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            buttonDone_SMA = new Button();
            buttonInfo_SMA = new Button();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(646, 294);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(buttonInfo_SMA);
            groupBox2.Controls.Add(buttonDone_SMA);
            groupBox2.Controls.Add(textBoxStopStep_SMA);
            groupBox2.Controls.Add(textBoxStartStep_SMA);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(0, 290);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(643, 160);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridViewResult_SMA);
            groupBox3.Controls.Add(label4);
            groupBox3.Location = new Point(652, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(420, 438);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 47);
            label2.Name = "label2";
            label2.Size = new Size(105, 25);
            label2.TabIndex = 1;
            label2.Text = "Старт шага:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(177, 47);
            label3.Name = "label3";
            label3.Size = new Size(111, 25);
            label3.TabIndex = 2;
            label3.Text = "Конец шага:";
            // 
            // textBoxStartStep_SMA
            // 
            textBoxStartStep_SMA.Location = new Point(12, 75);
            textBoxStartStep_SMA.Name = "textBoxStartStep_SMA";
            textBoxStartStep_SMA.Size = new Size(135, 31);
            textBoxStartStep_SMA.TabIndex = 3;
            // 
            // textBoxStopStep_SMA
            // 
            textBoxStopStep_SMA.Location = new Point(177, 75);
            textBoxStopStep_SMA.Name = "textBoxStopStep_SMA";
            textBoxStopStep_SMA.Size = new Size(136, 31);
            textBoxStopStep_SMA.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 27);
            label4.Name = "label4";
            label4.Size = new Size(93, 25);
            label4.TabIndex = 0;
            label4.Text = "Результат:";
            // 
            // dataGridViewResult_SMA
            // 
            dataGridViewResult_SMA.AllowUserToAddRows = false;
            dataGridViewResult_SMA.AllowUserToDeleteRows = false;
            dataGridViewResult_SMA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_SMA.Location = new Point(50, 55);
            dataGridViewResult_SMA.Name = "dataGridViewResult_SMA";
            dataGridViewResult_SMA.ReadOnly = true;
            dataGridViewResult_SMA.RowHeadersVisible = false;
            dataGridViewResult_SMA.RowHeadersWidth = 62;
            dataGridViewResult_SMA.Size = new Size(318, 368);
            dataGridViewResult_SMA.TabIndex = 1;
            // 
            // buttonDone_SMA
            // 
            buttonDone_SMA.BackColor = SystemColors.ActiveCaption;
            buttonDone_SMA.Location = new Point(507, 58);
            buttonDone_SMA.Name = "buttonDone_SMA";
            buttonDone_SMA.Size = new Size(130, 102);
            buttonDone_SMA.TabIndex = 5;
            buttonDone_SMA.Text = "Выполнить";
            buttonDone_SMA.UseVisualStyleBackColor = false;
            buttonDone_SMA.Click += this.buttonDone_SMA_Click;
            // 
            // buttonInfo_SMA
            // 
            buttonInfo_SMA.BackColor = SystemColors.Info;
            buttonInfo_SMA.Location = new Point(403, 106);
            buttonInfo_SMA.Name = "buttonInfo_SMA";
            buttonInfo_SMA.Size = new Size(98, 48);
            buttonInfo_SMA.TabIndex = 6;
            buttonInfo_SMA.Text = "Справка";
            buttonInfo_SMA.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Без_названия;
            pictureBox1.Location = new Point(3, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(640, 217);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 471);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMain";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMA).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox textBoxStopStep_SMA;
        private TextBox textBoxStartStep_SMA;
        private Label label2;
        private Label label3;
        private DataGridView dataGridViewResult_SMA;
        private Label label4;
        private Button buttonInfo_SMA;
        private Button buttonDone_SMA;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private PictureBox pictureBox1;
    }
}
