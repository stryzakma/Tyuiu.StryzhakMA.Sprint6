namespace Tyuiu.StryzhakMA.Sprint6.Task1.V20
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
            groupBox3 = new GroupBox();
            groupBox2 = new GroupBox();
            textBoxResult_SMA = new TextBox();
            groupBox4 = new GroupBox();
            buttonInfo_SMA = new Button();
            buttonDone_SMA = new Button();
            label1 = new Label();
            labelStart_SMA = new Label();
            textBoxStopStep_SMA = new TextBox();
            textBoxStartStep_SMA = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Location = new Point(0, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(482, 277);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // groupBox3
            // 
            groupBox3.Location = new Point(0, 305);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(482, 133);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ввод данных:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxResult_SMA);
            groupBox2.Location = new Point(488, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(300, 426);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных:";
            // 
            // textBoxResult_SMA
            // 
            textBoxResult_SMA.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_SMA.Location = new Point(6, 30);
            textBoxResult_SMA.Multiline = true;
            textBoxResult_SMA.Name = "textBoxResult_SMA";
            textBoxResult_SMA.ReadOnly = true;
            textBoxResult_SMA.ScrollBars = ScrollBars.Vertical;
            textBoxResult_SMA.Size = new Size(288, 390);
            textBoxResult_SMA.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(buttonInfo_SMA);
            groupBox4.Controls.Add(buttonDone_SMA);
            groupBox4.Controls.Add(label1);
            groupBox4.Controls.Add(labelStart_SMA);
            groupBox4.Controls.Add(textBoxStopStep_SMA);
            groupBox4.Controls.Add(textBoxStartStep_SMA);
            groupBox4.Location = new Point(0, 295);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(482, 150);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "Ввод данных:";
            // 
            // buttonInfo_SMA
            // 
            buttonInfo_SMA.BackColor = SystemColors.ControlDark;
            buttonInfo_SMA.Location = new Point(271, 102);
            buttonInfo_SMA.Name = "buttonInfo_SMA";
            buttonInfo_SMA.Size = new Size(96, 41);
            buttonInfo_SMA.TabIndex = 5;
            buttonInfo_SMA.Text = "Справка";
            buttonInfo_SMA.UseVisualStyleBackColor = false;
            // 
            // buttonDone_SMA
            // 
            buttonDone_SMA.BackColor = SystemColors.ActiveCaption;
            buttonDone_SMA.Location = new Point(373, 65);
            buttonDone_SMA.Name = "buttonDone_SMA";
            buttonDone_SMA.Size = new Size(109, 79);
            buttonDone_SMA.TabIndex = 4;
            buttonDone_SMA.Text = "Выполнить";
            buttonDone_SMA.UseVisualStyleBackColor = false;
            buttonDone_SMA.Click += buttonDone_SMA_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(166, 37);
            label1.Name = "label1";
            label1.Size = new Size(111, 25);
            label1.TabIndex = 3;
            label1.Text = "Конец шага:";
            // 
            // labelStart_SMA
            // 
            labelStart_SMA.AutoSize = true;
            labelStart_SMA.Location = new Point(12, 37);
            labelStart_SMA.Name = "labelStart_SMA";
            labelStart_SMA.Size = new Size(105, 25);
            labelStart_SMA.TabIndex = 2;
            labelStart_SMA.Text = "Старт шага:";
            // 
            // textBoxStopStep_SMA
            // 
            textBoxStopStep_SMA.Location = new Point(166, 65);
            textBoxStopStep_SMA.Name = "textBoxStopStep_SMA";
            textBoxStopStep_SMA.Size = new Size(141, 31);
            textBoxStopStep_SMA.TabIndex = 1;
            // 
            // textBoxStartStep_SMA
            // 
            textBoxStartStep_SMA.Location = new Point(12, 65);
            textBoxStartStep_SMA.Name = "textBoxStartStep_SMA";
            textBoxStartStep_SMA.Size = new Size(133, 31);
            textBoxStartStep_SMA.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox4);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += FormMain_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private GroupBox groupBox4;
        private TextBox textBoxStartStep_SMA;
        private TextBox textBoxResult_SMA;
        private Label label1;
        private Label labelStart_SMA;
        private TextBox textBoxStopStep_SMA;
        private Button buttonInfo_SMA;
        private Button buttonDone_SMA;
    }
}
