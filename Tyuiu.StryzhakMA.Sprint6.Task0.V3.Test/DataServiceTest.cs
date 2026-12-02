using Tyuiu.StryzhakMA.Sprint6.Task0.V3.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task0.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int x = 3;
            double wait = 4.154;
            double res = ds.Calculate(x);
            Assert.AreEqual(wait, res);
        }
    }
}
