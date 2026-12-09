using Tyuiu.PonkratevMM.Sprint6.Task3.V21.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task3.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculateFirstColumnSorted()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { 26, -15, 7, 1, -4 },
                { 14, 26, 22, 17, 27 },
                { -8, 31, 22, 34, 4 },
                { -18, 16, -2, 16, 27 },
                { 5, 2, -4, 16, 15 }
            };

            int[,] res = ds.Calculate(matrix);

            Assert.AreEqual(5, res.GetLength(0));
            Assert.AreEqual(5, res.GetLength(1));

            int[] expectedFirstColumn = { -18, -8, 5, 14, 26 };
            for (int i = 0; i < res.GetLength(0); i++)
            {
                Assert.AreEqual(expectedFirstColumn[i], res[i, 0], $"Первый столбец, строка {i}");
            }
        }

        [TestMethod]
        public void OtherColumnsRemainUnchanged()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[3, 3]
            {
                { 2, 1, 1 },
                { -1, 2, 2 },
                { 0, 3, 3 }
            };

            int[,] res = ds.Calculate(matrix);

            int[] expectedFirstColumn = { -1, 0, 2 };
            for (int i = 0; i < res.GetLength(0); i++)
            {
                Assert.AreEqual(expectedFirstColumn[i], res[i, 0], $"Первый столбец, строка {i}");
            }

            Assert.AreEqual(1, res[0, 1]);
            Assert.AreEqual(2, res[1, 1]);
            Assert.AreEqual(3, res[2, 1]);
            Assert.AreEqual(3, res[2, 2]);
        }
    }
}