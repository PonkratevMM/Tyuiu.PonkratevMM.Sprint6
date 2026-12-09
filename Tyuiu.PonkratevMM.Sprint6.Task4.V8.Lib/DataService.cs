using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PonkratevMM.Sprint6.Task4.V8.Lib
{
    public class DataService : ISprint6Task4V8
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] valueArray = new double[stopValue - startValue + 1];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 - x;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Sin(x) + (Math.Cos(x) + 1) / denominator + 2 * x;
                }

                valueArray[index] = Math.Round(y, 2);
                index++;
            }

            return valueArray;
        }
    }
}