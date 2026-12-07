using Tyuiu.StryzhakMA.Sprint6.Task6.V8.Lib;

namespace Tyuiu.StryzhakMA.Sprint6.Task6.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();

            string testText = "HqrX1 jNJC VLjXpq PA1R NnhEZ MNfYeB\n" +
                              "Tw1B vpZoG RwZn qdsTS RizdogMOZpCb\n" +
                              "GGLDMUi AWkgYPxi1mC GqzgGOOdwpd\n" +
                              "fPF NR ztMvvn XVZeHq HIwMbmO pvjFv\n" +
                              "MvGuVH BsmobjdwMQ VkNPKjfSHmgKrU";

            File.WriteAllText(tempPath, testText);

            string expected = "NnhEZ vpZoG RwZn RizdogMOZpCb GqzgGOOdwpd ztMvvn XVZeHq";

            string actual = ds.CollectTextFromFile(tempPath);

            Assert.AreEqual(expected, actual);

            File.Delete(tempPath);
        }
    }
}
