using System;
using System.Windows.Forms;
using Tyuiu.StryzhakMA.Sprint6.Task2.V24.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task2.V24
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

                dataGridViewResult_SMA.Rows.Clear();
                dataGridViewResult_SMA.Columns.Clear();
                dataGridViewResult_SMA.Columns.Add("X", "X");
                dataGridViewResult_SMA.Columns.Add("Fx", "F(x)");

                int currentX = startStep;
                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewResult_SMA.Rows.Add(currentX, valueArray[i]);
                    currentX++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные. Проверьте диапазон!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonInfo_SMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: вывести таблицу значений функции F(x).\nВыполнил: Стрыжак М.А.", "Справка");
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}