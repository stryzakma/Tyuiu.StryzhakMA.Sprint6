using System.Linq.Expressions;
using Tyuiu.StryzhakMA.Sprint6.Task0.V3.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task0.V3
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void buttonDone_SMA_Click(object sender, EventArgs e)
        {
            try
            {
                int x = Convert.ToInt32(textBoxVarX_SMA.Text);
                DataService ds = new DataService();
                double res = ds.Calculate(x);
                textBoxResult_SMA.Text = res.ToString("F3");
            }
            catch
            {
                MessageBox.Show("Введите корректное целое число!", "Ошибка");
            }

        }

        private void buttonInfo_SMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: вычислить выражение y = (4*x^3) / (x^3 - 1).\nВыполнил: Стрыжак М.А.", "Справка");
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}
