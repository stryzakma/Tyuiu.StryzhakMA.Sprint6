using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.StryzhakMA.Sprint6.Task4.V28.Lib
{
    public class DataService : ISprint6Task4V28
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x + 2.5;

                if (Math.Abs(denominator) < 0.0001)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double result = Math.Cos(2 * x) + (Math.Sin(x) / denominator) + (2.0 * x);
                    valueArray[count] = Math.Round(result, 2);
                }
                count++;
            }
            return valueArray;
        }
    }
}
