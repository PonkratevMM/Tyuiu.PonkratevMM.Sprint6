using Tyuiu.PonkratevMM.Sprint6.Task3.V21.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task3.V21
{
    public partial class FormMain : Form
    {
        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridViewMatrix.ColumnCount = matrix.GetLength(1);
            dataGridViewMatrix.RowCount = matrix.GetLength(0);

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                dataGridViewMatrix.Columns[j].Width = 25;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            int[,] result = ds.Calculate(matrix);

            textBoxResult.Lines = new string[]
            {
                "Отсортированный первый столбец:"
            };

            string line = "";
            for (int i = 0; i < result.GetLength(0); i++)
            {
                line += result[i, 0] + " ";
            }
            textBoxResult.Text = line.Trim();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИИПб-24-1 Понкратев М. М.",
                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}