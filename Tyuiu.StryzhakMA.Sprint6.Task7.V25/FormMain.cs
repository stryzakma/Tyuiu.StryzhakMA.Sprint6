using Tyuiu.StryzhakMA.Sprint6.Task7.V25.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task7.V25
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string path = "";
        int[,] matrix = new int[0, 0];
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_SMA_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialog1.FileName;
                try
                {
                    matrix = ds.GetMatrix(path);

                    dataGridViewIn_SMA.Rows.Clear();
                    dataGridViewIn_SMA.Columns.Clear();

                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        dataGridViewIn_SMA.Columns.Add("col" + j, "Столбец " + j);
                    }

                    for (int i = 0; i < matrix.GetLength(0); i++)
                    {
                        dataGridViewIn_SMA.Rows.Add();
                        for (int j = 0; j < matrix.GetLength(1); j++)
                        {
                            dataGridViewIn_SMA.Rows[i].Cells[j].Value = matrix[i, j];
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }

        }

        private void buttonDone_SMA_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(path)) return;

            try
            {
                
                int[,] changedMatrix = ds.GetMatrix(path);

                
                dataGridViewOut_SMA.Rows.Clear();
                dataGridViewOut_SMA.Columns.Clear();

                
                for (int j = 0; j < changedMatrix.GetLength(1); j++)
                {
                    dataGridViewOut_SMA.Columns.Add("col" + j, "Столб " + j);
                }

                
                for (int i = 0; i < changedMatrix.GetLength(0); i++)
                {
                    dataGridViewOut_SMA.Rows.Add();
                    for (int j = 0; j < changedMatrix.GetLength(1); j++)
                    {
                        dataGridViewOut_SMA.Rows[i].Cells[j].Value = changedMatrix[i, j];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void buttonSaveFile_SMA_Click(object sender, EventArgs e)
        {
            if (dataGridViewOut_SMA.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения. Сначала нажмите 'Выполнить'.");
                return;
            }

            saveFileDialog1.Filter = "CSV файлы (*.csv)|*.csv";
            saveFileDialog1.FileName = "OutPutFileTask7.csv";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string savePath = saveFileDialog1.FileName;

                using (StreamWriter sw = new StreamWriter(savePath))
                {
                    for (int i = 0; i < dataGridViewOut_SMA.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridViewOut_SMA.Columns.Count; j++)
                        {
                            sw.Write(dataGridViewOut_SMA.Rows[i].Cells[j].Value);
                            if (j < dataGridViewOut_SMA.Columns.Count - 1) sw.Write(",");
                        }
                        sw.WriteLine();
                    }
                }
                MessageBox.Show("Файл успешно сохранен!");
            }
        }

        private void buttonInfo_SMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: заменить в 7-м столбце числа, кратные 5, на 2.\nВыполнила: Стрыжак М.А.", "Справка");
        }
    }
}
