namespace Tyuiu.StryzhakMA.Sprint6.Task7.V25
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
            buttonSaveFile_SMA = new Button();
            buttonDone_SMA = new Button();
            buttonOpenFile_SMA = new Button();
            groupBox2 = new GroupBox();
            dataGridViewIn_SMA = new DataGridView();
            groupBox3 = new GroupBox();
            dataGridViewOut_SMA = new DataGridView();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_SMA).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_SMA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(buttonInfo_SMA);
            groupBox1.Controls.Add(buttonSaveFile_SMA);
            groupBox1.Controls.Add(buttonDone_SMA);
            groupBox1.Controls.Add(buttonOpenFile_SMA);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1070, 150);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // buttonInfo_SMA
            // 
            buttonInfo_SMA.Location = new Point(1012, 12);
            buttonInfo_SMA.Name = "buttonInfo_SMA";
            buttonInfo_SMA.Size = new Size(52, 51);
            buttonInfo_SMA.TabIndex = 3;
            buttonInfo_SMA.Text = "?";
            buttonInfo_SMA.UseVisualStyleBackColor = true;
            buttonInfo_SMA.Click += buttonInfo_SMA_Click;
            // 
            // buttonSaveFile_SMA
            // 
            buttonSaveFile_SMA.Location = new Point(957, 65);
            buttonSaveFile_SMA.Name = "buttonSaveFile_SMA";
            buttonSaveFile_SMA.Size = new Size(107, 85);
            buttonSaveFile_SMA.TabIndex = 2;
            buttonSaveFile_SMA.Text = "Сохранить файл";
            buttonSaveFile_SMA.UseVisualStyleBackColor = true;
            buttonSaveFile_SMA.Click += buttonSaveFile_SMA_Click;
            // 
            // buttonDone_SMA
            // 
            buttonDone_SMA.Location = new Point(836, 65);
            buttonDone_SMA.Name = "buttonDone_SMA";
            buttonDone_SMA.Size = new Size(115, 85);
            buttonDone_SMA.TabIndex = 1;
            buttonDone_SMA.Text = "Выполнить";
            buttonDone_SMA.UseVisualStyleBackColor = true;
            buttonDone_SMA.Click += buttonDone_SMA_Click;
            // 
            // buttonOpenFile_SMA
            // 
            buttonOpenFile_SMA.Location = new Point(724, 65);
            buttonOpenFile_SMA.Name = "buttonOpenFile_SMA";
            buttonOpenFile_SMA.Size = new Size(106, 85);
            buttonOpenFile_SMA.TabIndex = 0;
            buttonOpenFile_SMA.Text = "Открыть файл";
            buttonOpenFile_SMA.UseVisualStyleBackColor = true;
            buttonOpenFile_SMA.Click += buttonOpenFile_SMA_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewIn_SMA);
            groupBox2.Location = new Point(0, 156);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(527, 376);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных:";
            // 
            // dataGridViewIn_SMA
            // 
            dataGridViewIn_SMA.AllowUserToAddRows = false;
            dataGridViewIn_SMA.AllowUserToDeleteRows = false;
            dataGridViewIn_SMA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_SMA.BackgroundColor = SystemColors.AppWorkspace;
            dataGridViewIn_SMA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_SMA.Location = new Point(3, 27);
            dataGridViewIn_SMA.Name = "dataGridViewIn_SMA";
            dataGridViewIn_SMA.ReadOnly = true;
            dataGridViewIn_SMA.RowHeadersVisible = false;
            dataGridViewIn_SMA.RowHeadersWidth = 62;
            dataGridViewIn_SMA.Size = new Size(524, 343);
            dataGridViewIn_SMA.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridViewOut_SMA);
            groupBox3.Location = new Point(533, 156);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(537, 376);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных:";
            // 
            // dataGridViewOut_SMA
            // 
            dataGridViewOut_SMA.AllowUserToAddRows = false;
            dataGridViewOut_SMA.AllowUserToDeleteRows = false;
            dataGridViewOut_SMA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_SMA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_SMA.Location = new Point(6, 27);
            dataGridViewOut_SMA.Name = "dataGridViewOut_SMA";
            dataGridViewOut_SMA.ReadOnly = true;
            dataGridViewOut_SMA.RowHeadersVisible = false;
            dataGridViewOut_SMA.RowHeadersWidth = 62;
            dataGridViewOut_SMA.Size = new Size(525, 343);
            dataGridViewOut_SMA.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._2026_12_08_20_15_03;
            pictureBox1.Location = new Point(3, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(715, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1066, 532);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_SMA).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_SMA).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private DataGridView dataGridViewIn_SMA;
        private DataGridView dataGridViewOut_SMA;
        private Button buttonInfo_SMA;
        private Button buttonSaveFile_SMA;
        private Button buttonDone_SMA;
        private Button buttonOpenFile_SMA;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private PictureBox pictureBox1;
    }
}
