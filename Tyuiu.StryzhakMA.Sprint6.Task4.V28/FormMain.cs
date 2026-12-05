using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.StryzhakMA.Sprint6.Task4.V28.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task4.V28
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_SMA_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_SMA.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_SMA.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_SMA.Text = "";
                textBoxResult_SMA.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_SMA.AppendText("|    X     |   F(x)   |" + Environment.NewLine);
                textBoxResult_SMA.AppendText("+----------+----------+" + Environment.NewLine);

                int currentX = startStep;
                for (int i = 0; i < valueArray.Length; i++)
                {
                    string line = String.Format("| {0, -8} | {1, 8:F2} |", currentX, valueArray[i]);
                    textBoxResult_SMA.AppendText(line + Environment.NewLine);
                    currentX++;
                }
                textBoxResult_SMA.AppendText("+----------+----------+" + Environment.NewLine);

                chartResult_SMA.Series.Clear();
                Series series = new Series("F(x)");
                series.ChartType = SeriesChartType.Spline;
                series.BorderWidth = 2;
                chartResult_SMA.Series.Add(series);

                currentX = startStep;
                for (int i = 0; i < valueArray.Length; i++)
                {
                    series.Points.AddXY(currentX, valueArray[i]);
                    currentX++;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка ввода!", "Ошибка");
            }
        }


        private void buttonSave_SMA_Click(object sender, EventArgs e)
        {

            try
            {
                string path = @"OutPutFileTask4V28.txt";

                File.WriteAllText(path, textBoxResult_SMA.Text);

                MessageBox.Show("Файл успешно сохранен!\nОн находится в папке с программой (bin/Debug).", "Сохранение");
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении файла!", "Ошибка");
            }
        }

        private void buttonInfo_SMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: вывести таблицу, построить график и сохранить в файл.\nВыполнил: Стрыжак М.А.", "Справка");
        }
    }
}
