using Tyuiu.PonkratevMM.Sprint6.Task7.V14.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task7.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V14Test.csv");
            File.WriteAllText(path, "-14;8;-9\n7;-20;-18\n7;-5;4\n");

            int[,] res = ds.GetMatrix(path);

            Assert.AreEqual(3, res.GetLength(0));
            Assert.AreEqual(3, res.GetLength(1));

            int[] expectedSecondRow = { 7, 44, 44 };
            for (int j = 0; j < 3; j++)
            {
                Assert.AreEqual(expectedSecondRow[j], res[1, j], $"Столбец {j}");
            }

            Assert.AreEqual(-14, res[0, 0]);
            Assert.AreEqual(-5, res[2, 1]);
        }

        [TestMethod]
        public void OddValuesInSecondRowRemainUnchanged()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V14OddTest.csv");
            File.WriteAllText(path, "1;2\n7;-19\n3;4\n");

            int[,] res = ds.GetMatrix(path);

            Assert.AreEqual(7, res[1, 0]);
            Assert.AreEqual(-19, res[1, 1]);
        }
    }
}