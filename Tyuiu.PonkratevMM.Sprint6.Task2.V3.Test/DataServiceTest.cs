using Tyuiu.PonkratevMM.Sprint6.Task2.V3.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task2.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(11, res.Length);

            for (int i = 0; i < res.Length; i++)
            {
                Assert.IsFalse(double.IsNaN(res[i]), $"Элемент {i} = NaN (деление на ноль не обработано)");
            }
        }

        [TestMethod]
        public void CheckFirstValue()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);

            double expected = Math.Round(
                Math.Sin(-5) / (-5 + 1.2) + Math.Cos(-5) * 7 * (-5) - 2, 2);

            Assert.AreEqual(expected, res[0]);
        }
    }
}