using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.StryzhakMA.Sprint6.Task7.V25.Lib
{
    public class DataService : ISprint6Task7V25
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            char separator = lines[0].Contains(";") ? ';' : ',';
            string[] firstLineElements = lines[0].Split(separator);
            int cols = firstLineElements.Length;

            int[,] matrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                string[] elements = lines[i].Split(separator);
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
            int rows = matrix.GetLength(0);
            int[,] newMatrix = (int[,])matrix.Clone();
            int targetCol = 6;

            for (int i = 0; i < rows; i++)
            {
                if (newMatrix[i, targetCol] % 5 == 0 && newMatrix[i, targetCol] != 0)
                {
                    newMatrix[i, targetCol] = 2;
                }
            }
            return newMatrix;
        }
    }
}
