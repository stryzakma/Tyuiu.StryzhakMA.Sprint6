using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.StryzhakMA.Sprint6.Task7.V25.Lib
{
    public class DataService : ISprint6Task7V25
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;

            string firstLine = lines[0].Replace(" ", "").Replace(";", ",").Replace("\t", "");
            string[] firstLineElements = firstLine.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            int cols = firstLineElements.Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
               
                string cleanLine = lines[i].Replace(" ", "").Replace(";", ",").Replace("\t", "");
                string[] elements = cleanLine.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(elements[j]);
                }
            }

            
            int targetCol = 6;
            for (int i = 0; i < rows; i++)
            {
               
                if (matrix[i, targetCol] % 5 == 0 && matrix[i, targetCol] != 0)
                {
                    matrix[i, targetCol] = 2;
                }
            }

            return matrix;
        }

        public int[,] ChangeMatrix(int[,] matrix)
        {
            return matrix;
        }   
    }
}
