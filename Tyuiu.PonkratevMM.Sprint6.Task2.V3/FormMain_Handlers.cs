using Tyuiu.PonkratevMM.Sprint6.Task2.V3.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task2.V3
{
    public partial class FormMain : Form
    {
        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewFunction.Rows.Clear();
                chartFunction.Series["Series1"].Points.Clear();

                DataService ds = new DataService();
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxStop.Text);
                int len = stopValue - startValue;

                double[] valueArray = ds.GetMassFunction(startValue, stopValue);

                for (int i = 0; i < len + 1; i++)
                {
                    dataGridViewFunction.Rows.Add(startValue.ToString(), valueArray[i].ToString("0.00"));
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

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИИПб-24-1 Понкратев М. М.",
                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonDone_MouseEnter(object sender, EventArgs e)
        {
            buttonDone.BackColor = Color.Red;
        }

        private void buttonDone_MouseLeave(object sender, EventArgs e)
        {
            buttonDone.BackColor = Color.Green;
        }

        private void buttonDone_MouseDown(object sender, MouseEventArgs e)
        {
            buttonDone.BackColor = Color.Blue;
        }
    }
}