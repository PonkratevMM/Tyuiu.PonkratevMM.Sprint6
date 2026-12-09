using tyuiu.cources.programming.interfaces.Sprint6;
using System.Globalization;
using System.IO;
namespace Tyuiu.PonkratevMM.Sprint6.Task5.V24.Lib
{
    public class DataService : ISprint6Task5V24
    {
        public int len;

        public double[] LoadFromDataFile(string path)
        {
            CultureInfo ci = new CultureInfo("ru-RU");

            int count = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    count++;
                }
            }

            double[] valueArray = new double[count];
            int index = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    double value = double.Parse(line, ci);
                    valueArray[index] = value;
                    index++;
                }
            }

            System.Collections.Generic.List<double> zeros = new System.Collections.Generic.List<double>();
            for (int i = 0; i < valueArray.Length; i++)
            {
                if (valueArray[i] == 0)
                {
                    zeros.Add(Math.Round(valueArray[i], 3));
                }
            }

            len = zeros.Count;
            return zeros.ToArray();
        }
    }
}