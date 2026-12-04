using Tyuiu.StryzhakMA.Sprint6.Task3.V7.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task3.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int[,] matrix = {
                { 31, 25, -18, 12, 9 },
                { 6, 34, -2, 2, -18 },
                { -5, 4, 27, 4, -1 },
                { 4, 15, 34, -6, -10 },
                { 0, 8, 5, 14, -17 }
            };
            int[,] expected = {
                { 31, 25, -18, -6, 9 },
                { 6, 34, -2, 2, -18 },
                { -5, 4, 27, 4, -1 },
                { 4, 15, 34, 12, -10 },
                { 0, 8, 5, 14, -17 }
            };

            int[,] actual = ds.Calculate(matrix);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
