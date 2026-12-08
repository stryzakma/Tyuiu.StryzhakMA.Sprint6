using Tyuiu.StryzhakMA.Sprint6.Task7.V25.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task7.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string tempPath = Path.GetTempFileName();
            File.WriteAllLines(tempPath, new string[] {
                "1,2,3,4,5,6,10",
                "1,2,3,4,5,6,15",
                "1,2,3,4,5,6,7"
            });

            int[,] matrix = ds.GetMatrix(tempPath);
            int[,] changed = ds.ChangeMatrix(matrix);
            Assert.AreEqual(2, changed[0, 6]); 
            Assert.AreEqual(2, changed[1, 6]); 
            Assert.AreEqual(7, changed[2, 6]); 

            File.Delete(tempPath);
        }
    }
}
