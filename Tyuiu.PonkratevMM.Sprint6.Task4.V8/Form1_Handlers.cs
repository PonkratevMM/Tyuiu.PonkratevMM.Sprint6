using Tyuiu.PonkratevMM.Sprint6.Task4.V8.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task4.V8
{
    public partial class FormMain : Form
    {
        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxStop.Text);
                int len = stopValue - startValue;

                DataService ds = new DataService();
                double[] valueArray = ds.GetMassFunction(startValue, stopValue);

                textBoxResult.Text = "";
                chartFunction.Series["Series1"].Points.Clear();

                for (int i = 0; i <= len; i++)
                {
                    textBoxResult.AppendText("F(" + startValue + ") = " + valueArray[i].ToString("0.00") + Environment.NewLine);
                    chartFunction.Series["Series1"].Points.AddXY(startValue, valueArray[i]);
                    startValue++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"C:\Users\matve\source\repos\Tyuiu.PonkratevMM.Sprint6\OutPutFileTask4V8.txt";
                File.WriteAllText(path, textBoxResult.Text);

                DialogResult dialogResult = MessageBox.Show(
                    "Файл " + path + " сохранён успешно.\nОткрыть его в блокноте?",
                    "Сохранение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start("notepad.exe", path);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении файла", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}