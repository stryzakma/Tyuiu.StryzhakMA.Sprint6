namespace Tyuiu.StryzhakMA.Sprint6.Task5.V3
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            buttonInfo_SMA = new Button();
            buttonOpenFile_SMA = new Button();
            buttonDone_SMA = new Button();
            groupBox2 = new GroupBox();
            chartResult_SMA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewResult_SMA = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_SMA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMA).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(buttonInfo_SMA);
            groupBox1.Controls.Add(buttonOpenFile_SMA);
            groupBox1.Controls.Add(buttonDone_SMA);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(890, 135);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._2026_12_06_22_39_16;
            pictureBox1.Location = new Point(3, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(523, 87);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // buttonInfo_SMA
            // 
            buttonInfo_SMA.BackColor = SystemColors.Info;
            buttonInfo_SMA.Location = new Point(532, 77);
            buttonInfo_SMA.Name = "buttonInfo_SMA";
            buttonInfo_SMA.Size = new Size(103, 51);
            buttonInfo_SMA.TabIndex = 2;
            buttonInfo_SMA.Text = "Справка";
            buttonInfo_SMA.UseVisualStyleBackColor = false;
            buttonInfo_SMA.Click += buttonInfo_SMA_Click;
            // 
            // buttonOpenFile_SMA
            // 
            buttonOpenFile_SMA.BackColor = Color.FromArgb(255, 192, 255);
            buttonOpenFile_SMA.Location = new Point(641, 44);
            buttonOpenFile_SMA.Name = "buttonOpenFile_SMA";
            buttonOpenFile_SMA.Size = new Size(120, 84);
            buttonOpenFile_SMA.TabIndex = 1;
            buttonOpenFile_SMA.Text = "Открыть файл";
            buttonOpenFile_SMA.UseVisualStyleBackColor = false;
            buttonOpenFile_SMA.Click += buttonOpenFile_SMA_Click;
            // 
            // buttonDone_SMA
            // 
            buttonDone_SMA.BackColor = SystemColors.ActiveCaption;
            buttonDone_SMA.Location = new Point(767, 44);
            buttonDone_SMA.Name = "buttonDone_SMA";
            buttonDone_SMA.Size = new Size(117, 84);
            buttonDone_SMA.TabIndex = 0;
            buttonDone_SMA.Text = "Выполнить";
            buttonDone_SMA.UseVisualStyleBackColor = false;
            buttonDone_SMA.Click += buttonDone_SMA_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chartResult_SMA);
            groupBox2.Controls.Add(dataGridViewResult_SMA);
            groupBox2.Location = new Point(0, 134);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(890, 397);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных:";
            // 
            // chartResult_SMA
            // 
            chartArea1.Name = "ChartArea1";
            chartResult_SMA.ChartAreas.Add(chartArea1);
            chartResult_SMA.Location = new Point(296, 30);
            chartResult_SMA.Name = "chartResult_SMA";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            chartResult_SMA.Series.Add(series1);
            chartResult_SMA.Size = new Size(588, 346);
            chartResult_SMA.TabIndex = 1;
            chartResult_SMA.Text = "chart1";
            // 
            // dataGridViewResult_SMA
            // 
            dataGridViewResult_SMA.AllowUserToAddRows = false;
            dataGridViewResult_SMA.AllowUserToDeleteRows = false;
            dataGridViewResult_SMA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_SMA.Location = new Point(6, 30);
            dataGridViewResult_SMA.Name = "dataGridViewResult_SMA";
            dataGridViewResult_SMA.ReadOnly = true;
            dataGridViewResult_SMA.RowHeadersVisible = false;
            dataGridViewResult_SMA.RowHeadersWidth = 62;
            dataGridViewResult_SMA.Size = new Size(235, 346);
            dataGridViewResult_SMA.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 529);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMain";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartResult_SMA).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dataGridViewResult_SMA;
        private Button buttonInfo_SMA;
        private Button buttonOpenFile_SMA;
        private Button buttonDone_SMA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_SMA;
        private PictureBox pictureBox1;
    }
}
