using Tyuiu.StryzhakMA.Sprint6.Task5.V3.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task5.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string tempPath = Path.GetTempFileName();
            string[] fileLines = { "1", "2,5", "3", "-2,6", "-5" };
            File.WriteAllLines(tempPath, fileLines);
            double[] expected = { 2.5, -2.6 };

            double[] actual = ds.LoadFromDataFile(tempPath);

            CollectionAssert.AreEqual(expected, actual);
            File.Delete(tempPath);
        }
    }
}
