namespace Tyuiu.StryzhakMA.Sprint6.Task0.V3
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
            pictureBox_SMA = new PictureBox();
            labelCondition_SMA = new Label();
            groupBox2 = new GroupBox();
            textBoxVarX_SMA = new TextBox();
            labelVarX_SMA = new Label();
            groupBox3 = new GroupBox();
            buttonInfo_SMA = new Button();
            buttonDone_SMA = new Button();
            textBoxResult_SMA = new TextBox();
            labelResult_SMA = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_SMA).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox_SMA);
            groupBox1.Controls.Add(labelCondition_SMA);
            groupBox1.Location = new Point(26, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(736, 243);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // pictureBox_SMA
            // 
            pictureBox_SMA.Image = Properties.Resources.Формула;
            pictureBox_SMA.Location = new Point(496, 30);
            pictureBox_SMA.Name = "pictureBox_SMA";
            pictureBox_SMA.Size = new Size(117, 71);
            pictureBox_SMA.TabIndex = 1;
            pictureBox_SMA.TabStop = false;
            // 
            // labelCondition_SMA
            // 
            labelCondition_SMA.AutoSize = true;
            labelCondition_SMA.Location = new Point(15, 27);
            labelCondition_SMA.Name = "labelCondition_SMA";
            labelCondition_SMA.Size = new Size(302, 25);
            labelCondition_SMA.TabIndex = 0;
            labelCondition_SMA.Text = "Вычислить выражение по формуле";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxVarX_SMA);
            groupBox2.Controls.Add(labelVarX_SMA);
            groupBox2.Location = new Point(26, 249);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(334, 196);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // textBoxVarX_SMA
            // 
            textBoxVarX_SMA.Location = new Point(36, 78);
            textBoxVarX_SMA.Name = "textBoxVarX_SMA";
            textBoxVarX_SMA.Size = new Size(234, 31);
            textBoxVarX_SMA.TabIndex = 2;
            // 
            // labelVarX_SMA
            // 
            labelVarX_SMA.AutoSize = true;
            labelVarX_SMA.Location = new Point(15, 36);
            labelVarX_SMA.Name = "labelVarX_SMA";
            labelVarX_SMA.Size = new Size(130, 25);
            labelVarX_SMA.TabIndex = 1;
            labelVarX_SMA.Text = "Переменная Х";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(buttonInfo_SMA);
            groupBox3.Controls.Add(buttonDone_SMA);
            groupBox3.Controls.Add(textBoxResult_SMA);
            groupBox3.Controls.Add(labelResult_SMA);
            groupBox3.Location = new Point(366, 249);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(396, 196);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных";
            // 
            // buttonInfo_SMA
            // 
            buttonInfo_SMA.BackColor = SystemColors.Info;
            buttonInfo_SMA.Location = new Point(221, 134);
            buttonInfo_SMA.Name = "buttonInfo_SMA";
            buttonInfo_SMA.Size = new Size(64, 55);
            buttonInfo_SMA.TabIndex = 4;
            buttonInfo_SMA.Text = "?";
            buttonInfo_SMA.UseVisualStyleBackColor = false;
            buttonInfo_SMA.Click += buttonInfo_SMA_Click;
            // 
            // buttonDone_SMA
            // 
            buttonDone_SMA.BackColor = SystemColors.GradientActiveCaption;
            buttonDone_SMA.Location = new Point(101, 115);
            buttonDone_SMA.Name = "buttonDone_SMA";
            buttonDone_SMA.Size = new Size(114, 75);
            buttonDone_SMA.TabIndex = 3;
            buttonDone_SMA.Text = "Выполнить";
            buttonDone_SMA.UseVisualStyleBackColor = false;
            buttonDone_SMA.Click += buttonDone_SMA_Click;
            // 
            // textBoxResult_SMA
            // 
            textBoxResult_SMA.Location = new Point(101, 78);
            textBoxResult_SMA.Name = "textBoxResult_SMA";
            textBoxResult_SMA.ReadOnly = true;
            textBoxResult_SMA.Size = new Size(216, 31);
            textBoxResult_SMA.TabIndex = 2;
            // 
            // labelResult_SMA
            // 
            labelResult_SMA.AutoSize = true;
            labelResult_SMA.Location = new Point(24, 36);
            labelResult_SMA.Name = "labelResult_SMA";
            labelResult_SMA.Size = new Size(89, 25);
            labelResult_SMA.TabIndex = 1;
            labelResult_SMA.Text = "Результат";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 3 | Стрыжак М. А.";
            Load += FormMain_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_SMA).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label labelCondition_SMA;
        private Label labelVarX_SMA;
        private TextBox textBoxVarX_SMA;
        private Label labelResult_SMA;
        private Button buttonDone_SMA;
        private TextBox textBoxResult_SMA;
        private Button buttonInfo_SMA;
        private PictureBox pictureBox_SMA;
    }
}
