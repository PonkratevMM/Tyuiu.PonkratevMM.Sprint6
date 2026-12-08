using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PonkratevMM.Sprint6.Task1.V20.Lib
{
    public class DataService : ISprint6Task1V20
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] valueArray = new double[stopValue - startValue + 1];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) - 2 * x;
                double y;
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (2 * x - 3) / denominator + 5 * x - Math.Sin(x);
                }
                valueArray[index] = Math.Round(y, 2);
                index++;
            }
            return valueArray;
        }
    }
}