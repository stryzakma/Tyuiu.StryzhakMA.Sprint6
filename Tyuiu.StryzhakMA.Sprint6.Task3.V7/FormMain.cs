using Tyuiu.StryzhakMA.Sprint6.Task3.V7.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task3.V7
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
                int[,] matrix = {
                    { 31, 25, -18, 12, 9 },
                    { 6, 34, -2, 2, -18 },
                    { -5, 4, 27, 4, -1 },
                    { 4, 15, 34, -6, -10 },
                    { 0, 8, 5, 14, -17 }
                };

                int[,] resultMatrix = ds.Calculate(matrix);
                dataGridViewResult_SMA.Rows.Clear();
                dataGridViewResult_SMA.Columns.Clear();
                for (int j = 0; j < 5; j++)
                {
                    dataGridViewResult_SMA.Columns.Add("Col" + j, "Столбец " + (j + 1));
                }

                for (int i = 0; i < 5; i++)
                {
                    dataGridViewResult_SMA.Rows.Add();
                    for (int j = 0; j < 5; j++)
                    {
                        dataGridViewResult_SMA.Rows[i].Cells[j].Value = resultMatrix[i, j];
                    }
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при выводе матрицы!", "Ошибка");
            }
        }

        private void buttonInfo_SMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: отсортировать 4-й столбец матрицы по возрастанию.\nВыполнил: Стрыжак М.А.", "Справка");
        }
    }
}
