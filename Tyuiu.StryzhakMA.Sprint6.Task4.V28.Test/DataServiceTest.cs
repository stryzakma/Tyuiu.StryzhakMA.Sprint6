using Tyuiu.StryzhakMA.Sprint6.Task4.V28.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task4.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;
            double[] expected = {
                -11.22, -8.65, -4.76, -6.47, -2.98,
                1.00,
                1.82, 3.55, 6.99, 7.74, 9.03
            };

            double[] actual = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
