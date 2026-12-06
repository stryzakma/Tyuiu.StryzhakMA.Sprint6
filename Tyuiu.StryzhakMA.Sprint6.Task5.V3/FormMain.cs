using Tyuiu.StryzhakMA.Sprint6.Task5.V3.Lib;
using System.Windows.Forms.DataVisualization.Charting;
namespace Tyuiu.StryzhakMA.Sprint6.Task5.V3
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string path = @"InPutDataFileTask5V3.txt";
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_SMA_Click(object sender, EventArgs e)
        {
            try
            {

                if (!File.Exists(path))
                {
                    MessageBox.Show("Файл InPutDataFileTask5V3.txt не найден в папке с программой (bin/Debug)!");
                    return;
                }

                double[] valueArray = ds.LoadFromDataFile(path);


                dataGridViewResult_SMA.Rows.Clear();
                dataGridViewResult_SMA.Columns.Clear();
                dataGridViewResult_SMA.Columns.Add("Index", "№");
                dataGridViewResult_SMA.Columns.Add("Value", "Значение");


                chartResult_SMA.Series[0].Points.Clear();
                chartResult_SMA.Series[0].ChartType = SeriesChartType.Column;

                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewResult_SMA.Rows.Add(i + 1, valueArray[i]);
                    chartResult_SMA.Series[0].Points.AddXY(i + 1, valueArray[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void buttonOpenFile_SMA_Click(object sender, EventArgs e)
        {
            if (File.Exists(path))
            {
                System.Diagnostics.Process.Start("notepad.exe", path);
            }
            else
            {
                MessageBox.Show("Файл не найден в папке bin/Debug!");
            }
        }

        private void buttonInfo_SMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: считать данные из файла, вывести в таблицу и построить диаграмму.\nВыполнила: Стрыжак М.А.", "Справка");
        }
    }
}
