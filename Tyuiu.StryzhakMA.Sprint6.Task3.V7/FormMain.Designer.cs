namespace Tyuiu.StryzhakMA.Sprint6.Task3.V7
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
            dataGridViewResult_SMA = new DataGridView();
            buttonDone_SMA = new Button();
            buttonInfo_SMA = new Button();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(554, 339);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewResult_SMA);
            groupBox2.Location = new Point(560, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(405, 438);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных:";
            // 
            // dataGridViewResult_SMA
            // 
            dataGridViewResult_SMA.AllowUserToAddRows = false;
            dataGridViewResult_SMA.AllowUserToDeleteRows = false;
            dataGridViewResult_SMA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_SMA.Location = new Point(6, 30);
            dataGridViewResult_SMA.Name = "dataGridViewResult_SMA";
            dataGridViewResult_SMA.ReadOnly = true;
            dataGridViewResult_SMA.RowHeadersWidth = 62;
            dataGridViewResult_SMA.Size = new Size(393, 402);
            dataGridViewResult_SMA.TabIndex = 0;
            // 
            // buttonDone_SMA
            // 
            buttonDone_SMA.BackColor = SystemColors.ActiveCaption;
            buttonDone_SMA.Location = new Point(12, 345);
            buttonDone_SMA.Name = "buttonDone_SMA";
            buttonDone_SMA.Size = new Size(146, 93);
            buttonDone_SMA.TabIndex = 1;
            buttonDone_SMA.Text = "Выполнить";
            buttonDone_SMA.UseVisualStyleBackColor = false;
            buttonDone_SMA.Click += buttonDone_SMA_Click;
            // 
            // buttonInfo_SMA
            // 
            buttonInfo_SMA.BackColor = SystemColors.Info;
            buttonInfo_SMA.Location = new Point(164, 383);
            buttonInfo_SMA.Name = "buttonInfo_SMA";
            buttonInfo_SMA.Size = new Size(103, 55);
            buttonInfo_SMA.TabIndex = 2;
            buttonInfo_SMA.Text = "Справка";
            buttonInfo_SMA.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._2026_12_05_00_28_52;
            pictureBox1.Location = new Point(3, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(545, 306);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(965, 450);
            Controls.Add(buttonInfo_SMA);
            Controls.Add(buttonDone_SMA);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 7 | Стрыжак М. А.";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMA).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dataGridViewResult_SMA;
        private Button buttonDone_SMA;
        private Button buttonInfo_SMA;
        private PictureBox pictureBox1;
    }
}
