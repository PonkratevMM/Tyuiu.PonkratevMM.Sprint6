using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PonkratevMM.Sprint6.Task3.V21.Lib
{
    public class DataService : ISprint6Task3V21

    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);

            int[] firstColumn = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                firstColumn[i] = matrix[i, 0];
            }

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = i + 1; j < rows; j++)
                {
                    if (firstColumn[i] > firstColumn[j])
                    {
                        int temp = firstColumn[i];
                        firstColumn[i] = firstColumn[j];
                        firstColumn[j] = temp;
                    }
                }
            }

            int[,] result = (int[,])matrix.Clone();
            for (int i = 0; i < rows; i++)
            {
                result[i, 0] = firstColumn[i];
            }

            return result;
        }
    }
}