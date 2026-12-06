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
            File.WriteAllLines(tempPath, new string[] { "1", "2,5", "-3", "0", "10,5" });

            double[] expected = { 1, 2.5, -3, 0, 10.5 };
            double[] actual = ds.LoadFromDataFile(tempPath);

            CollectionAssert.AreEqual(expected, actual);

            File.Delete(tempPath);
        }
    }
}
