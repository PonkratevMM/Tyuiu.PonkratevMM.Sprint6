using Tyuiu.PonkratevMM.Sprint6.Task7.V14.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task7.V14
{
    public partial class Form1 : Form
    {
        private int[,] LoadFromFileData(string path)
        {
            string fileData = File.ReadAllText(path);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j]);
                }
            }

            return matrix;
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask7V14.ShowDialog() == DialogResult.OK)
            {
                int[,] matrix = LoadFromFileData(openFileDialogTask7V14.FileName);

                dataGridViewIn.ColumnCount = matrix.GetLength(1);
                dataGridViewIn.RowCount = matrix.GetLength(0);
                dataGridViewOut.ColumnCount = matrix.GetLength(1);
                dataGridViewOut.RowCount = matrix.GetLength(0);

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    dataGridViewIn.Columns[j].Width = 25;
                    dataGridViewOut.Columns[j].Width = 25;
                }

                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        dataGridViewIn.Rows[i].Cells[j].Value = matrix[i, j];
                        dataGridViewOut.Rows[i].Cells[j].Value = matrix[i, j];
                    }
                }

                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            int[,] result = ds.GetMatrix(openFileDialogTask7V14.FileName);

            for (int i = 0; i < result.GetLength(0); i++)
            {
                for (int j = 0; j < result.GetLength(1); j++)
                {
                    dataGridViewOut.Rows[i].Cells[j].Value = result[i, j];
                }
            }

            buttonSave.Enabled = true;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialogTask7V14.InitialDirectory = System.IO.Path.GetDirectoryName(
                    System.Reflection.Assembly.GetExecutingAssembly().Location);

                if (saveFileDialogTask7V14.ShowDialog() == DialogResult.OK)
                {
                    string path = saveFileDialogTask7V14.FileName;
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }

                    int rows = dataGridViewOut.RowCount;
                    int cols = dataGridViewOut.ColumnCount;

                    string output = "";
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            output += dataGridViewOut.Rows[i].Cells[j].Value;
                            if (j < cols - 1)
                            {
                                output += ";";
                            }
                        }
                        output += Environment.NewLine;
                    }

                    File.WriteAllText(path, output);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении файла", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИИПб-24-1 Понкратев М. М.",
                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonOpenFile_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton.SetToolTip(buttonOpenFile, "Открыть файл CSV");
        }

        private void buttonDone_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton.SetToolTip(buttonDone, "Выполнить обработку матрицы");
        }

        private void buttonSave_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton.SetToolTip(buttonSave, "Сохранить результат в CSV");
        }
    }
}