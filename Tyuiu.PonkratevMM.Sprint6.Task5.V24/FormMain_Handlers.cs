using Tyuiu.PonkratevMM.Sprint6.Task5.V24.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task5.V24
{
    public partial class FormMain : Form
    {
        private string path = @"C:\Users\matve\source\repos\Tyuiu.PonkratevMM.Sprint6\Tyuiu.PonkratevMM.Sprint6.Task5.V24\InPutDataFileTask5V24.txt";

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            double[] result = ds.LoadFromDataFile(path);

            dataGridViewValue.Columns.Clear();
            dataGridViewValue.Columns.Add("Номер", "Номер");
            dataGridViewValue.Columns.Add("Значение", "Значение");
            dataGridViewValue.Columns[0].Width = 70;
            dataGridViewValue.Columns[1].Width = 120;

            chartValue.Series["Series1"].Points.Clear();

            dataGridViewValue.Rows.Clear();
            for (int i = 0; i < ds.len; i++)
            {
                dataGridViewValue.Rows.Add(i.ToString(), result[i].ToString("0.000"));
                chartValue.Series["Series1"].Points.AddXY(i, result[i]);
            }
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("notepad.exe", path);
            }
            catch
            {
                MessageBox.Show("Ошибка открытия файла", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИИПб-24-1 Понкратев М. М.",
                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}