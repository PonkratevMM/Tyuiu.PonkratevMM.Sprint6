using Tyuiu.PonkratevMM.Sprint6.Task0.V10.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task0.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(2);
            double wait = 37.560;
            Assert.AreEqual(res, wait);
        }
    }
}
