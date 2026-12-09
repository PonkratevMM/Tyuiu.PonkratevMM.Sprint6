using Tyuiu.PonkratevMM.Sprint6.Task5.V24.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task5.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V24Test.txt");
            File.WriteAllText(path, "0\n-3\n0\n5\n0\n");

            double[] res = ds.LoadFromDataFile(path);

            Assert.AreEqual(3, res.Length);
            foreach (double value in res)
            {
                Assert.AreEqual(0, value);
            }

            Assert.AreEqual(3, ds.len);
        }
    }
}