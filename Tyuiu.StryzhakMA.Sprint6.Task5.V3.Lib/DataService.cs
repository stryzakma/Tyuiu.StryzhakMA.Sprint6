using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.StryzhakMA.Sprint6.Task5.V3.Lib
{
    public class DataService : ISprint6Task5V3
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<double> values = new List<double>();

            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    string cleanLine = line.Replace(',', '.');
                    double num = Convert.ToDouble(cleanLine, System.Globalization.CultureInfo.InvariantCulture);

                    if (num % 1 != 0)
                    {
                        values.Add(Math.Round(num, 3));
                    }
                }
            }
            return values.ToArray();
        }
    }
}
