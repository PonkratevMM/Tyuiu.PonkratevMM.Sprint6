using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PonkratevMM.Sprint6.Task2.V3.Lib
{
    public class DataService : ISprint6Task2V3
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] valueArray = new double[stopValue - startValue + 1];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x + 1.2;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Sin(x) / denominator + Math.Cos(x) * 7 * x - 2;
                }

                valueArray[index] = Math.Round(y, 2);
                index++;
            }

            return valueArray;
        }
    }
}