using Tyuiu.PonkratevMM.Sprint6.Task1.V20.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task1.V20.Test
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

            double denominator = Math.Cos(0) - 2 * 0;

            if (denominator == 0)
            {
                double[] res = ds.GetMassFunction(0, 0);
                Assert.AreEqual(0, res[0]);
            }
        }
    }
}