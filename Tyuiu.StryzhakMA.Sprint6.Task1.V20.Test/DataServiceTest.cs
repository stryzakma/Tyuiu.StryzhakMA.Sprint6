using Tyuiu.StryzhakMA.Sprint6.Task1.V20.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task1.V20.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int startValue = -1;
            int stopValue = 1;

            double[] expected = { -6.13, -3, 4.84 };
            double[] actual = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
