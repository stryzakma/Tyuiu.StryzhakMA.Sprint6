namespace Tyuiu.StryzhakMA.Sprint6.Task4.V28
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
            groupBox2 = new GroupBox();
            buttonSave_SMA = new Button();
            buttonDone_SMA = new Button();
            buttonInfo_SMA = new Button();
            textBoxStopStep_SMA = new TextBox();
            textBoxStartStep_SMA = new TextBox();
            label1 = new Label();
            label2 = new Label();
            groupBox3 = new GroupBox();
            chartResult_SMA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            textBoxResult_SMA = new TextBox();
            label3 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_SMA).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(577, 315);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Без_названия__1_;
            pictureBox1.Location = new Point(3, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(568, 277);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(buttonSave_SMA);
            groupBox2.Controls.Add(buttonDone_SMA);
            groupBox2.Controls.Add(buttonInfo_SMA);
            groupBox2.Controls.Add(textBoxStopStep_SMA);
            groupBox2.Controls.Add(textBoxStartStep_SMA);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(0, 310);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(577, 178);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных:";
            // 
            // buttonSave_SMA
            // 
            buttonSave_SMA.BackColor = Color.FromArgb(128, 255, 128);
            buttonSave_SMA.Location = new Point(333, 66);
            buttonSave_SMA.Name = "buttonSave_SMA";
            buttonSave_SMA.Size = new Size(112, 45);
            buttonSave_SMA.TabIndex = 1;
            buttonSave_SMA.Text = "Сохранить";
            buttonSave_SMA.UseVisualStyleBackColor = false;
            buttonSave_SMA.Click += buttonSave_SMA_Click;
            // 
            // buttonDone_SMA
            // 
            buttonDone_SMA.BackColor = SystemColors.WindowFrame;
            buttonDone_SMA.Location = new Point(450, 55);
            buttonDone_SMA.Name = "buttonDone_SMA";
            buttonDone_SMA.RightToLeft = RightToLeft.No;
            buttonDone_SMA.Size = new Size(121, 112);
            buttonDone_SMA.TabIndex = 6;
            buttonDone_SMA.Text = "Выполнить";
            buttonDone_SMA.UseVisualStyleBackColor = false;
            buttonDone_SMA.Click += buttonDone_SMA_Click;
            // 
            // buttonInfo_SMA
            // 
            buttonInfo_SMA.BackColor = SystemColors.ControlDark;
            buttonInfo_SMA.Location = new Point(333, 114);
            buttonInfo_SMA.Name = "buttonInfo_SMA";
            buttonInfo_SMA.Size = new Size(111, 53);
            buttonInfo_SMA.TabIndex = 5;
            buttonInfo_SMA.Text = "Справка";
            buttonInfo_SMA.UseVisualStyleBackColor = false;
            buttonInfo_SMA.Click += buttonInfo_SMA_Click;
            // 
            // textBoxStopStep_SMA
            // 
            textBoxStopStep_SMA.Location = new Point(175, 80);
            textBoxStopStep_SMA.Name = "textBoxStopStep_SMA";
            textBoxStopStep_SMA.Size = new Size(131, 31);
            textBoxStopStep_SMA.TabIndex = 4;
            // 
            // textBoxStartStep_SMA
            // 
            textBoxStartStep_SMA.Location = new Point(12, 80);
            textBoxStartStep_SMA.Name = "textBoxStartStep_SMA";
            textBoxStartStep_SMA.Size = new Size(127, 31);
            textBoxStartStep_SMA.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 40);
            label1.Name = "label1";
            label1.Size = new Size(105, 25);
            label1.TabIndex = 1;
            label1.Text = "Старт шага:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(165, 40);
            label2.Name = "label2";
            label2.Size = new Size(111, 25);
            label2.TabIndex = 2;
            label2.Text = "Конец шага:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chartResult_SMA);
            groupBox3.Controls.Add(textBoxResult_SMA);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(583, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(700, 488);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных:";
            // 
            // chartResult_SMA
            // 
            chartArea1.Name = "ChartArea1";
            chartResult_SMA.ChartAreas.Add(chartArea1);
            chartResult_SMA.Location = new Point(279, 76);
            chartResult_SMA.Name = "chartResult_SMA";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Name = "Series1";
            chartResult_SMA.Series.Add(series1);
            chartResult_SMA.Size = new Size(385, 366);
            chartResult_SMA.TabIndex = 6;
            chartResult_SMA.Text = "chartResult_SMA";
            // 
            // textBoxResult_SMA
            // 
            textBoxResult_SMA.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_SMA.Location = new Point(17, 76);
            textBoxResult_SMA.Multiline = true;
            textBoxResult_SMA.Name = "textBoxResult_SMA";
            textBoxResult_SMA.ReadOnly = true;
            textBoxResult_SMA.ScrollBars = ScrollBars.Vertical;
            textBoxResult_SMA.Size = new Size(256, 366);
            textBoxResult_SMA.TabIndex = 5;
            textBoxResult_SMA.WordWrap = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 27);
            label3.Name = "label3";
            label3.Size = new Size(89, 25);
            label3.TabIndex = 3;
            label3.Text = "Результат";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 489);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMain";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_SMA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxStopStep_SMA;
        private TextBox textBoxStartStep_SMA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_SMA;
        private TextBox textBoxResult_SMA;
        private Button buttonDone_SMA;
        private Button buttonInfo_SMA;
        private Button buttonSave_SMA;
        private PictureBox pictureBox1;
    }
}
