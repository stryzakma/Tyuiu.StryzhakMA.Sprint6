using Tyuiu.StryzhakMA.Sprint6.Task1.V20.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task1.V20
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_SMA_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_SMA.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_SMA.Text);
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                textBoxResult_SMA.Text = "";

                textBoxResult_SMA.AppendText("+---------+---------+" + Environment.NewLine);
                textBoxResult_SMA.AppendText("|    X    |   F(x)  |" + Environment.NewLine);
                textBoxResult_SMA.AppendText("+---------+---------+" + Environment.NewLine);

                for (int i = 0; i < valueArray.Length; i++)
                {
                    string line = String.Format("| {0, -8}| {1, 8:F2}|", startStep + i, valueArray[i]);
                    textBoxResult_SMA.AppendText(line + Environment.NewLine);
                }

                textBoxResult_SMA.AppendText("+---------+---------+" + Environment.NewLine);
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
