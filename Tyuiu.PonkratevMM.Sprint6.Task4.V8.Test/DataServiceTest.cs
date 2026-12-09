using Tyuiu.PonkratevMM.Sprint6.Task4.V8.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task4.V8.Test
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
        public void DivisionByZeroReturnsZero()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(2, 2);

            Assert.AreEqual(0, res[0]);
        }

        [TestMethod]
        public void CheckValueAtZero()
        {
            DataService ds = new DataService();

            double expected = Math.Round(
                Math.Sin(0) + (Math.Cos(0) + 1) / (2 - 0) + 2 * 0, 2);

            double[] res = ds.GetMassFunction(0, 0);
            Assert.AreEqual(expected, res[0]);
        }
    }
}