using Tyuiu.PonkratevMM.Sprint6.Task6.V25.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task6.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V25Test.txt");
            File.WriteAllText(path, "abc\nEfg\noe\nxyz\nkE\n");

            string res = ds.CollectTextFromFile(path);

            Assert.AreEqual("Efg oe kE", res);
        }
    }
}