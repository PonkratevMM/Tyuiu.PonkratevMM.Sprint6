using Tyuiu.PonkratevMM.Sprint6.Task1.V20.Lib;
using System.Text;

namespace Tyuiu.PonkratevMM.Sprint6.Task1.V20
{
    public partial class FormMain : Form
    {
        private DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_PMM_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_PMM.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_PMM.Text);

                string strLine;

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_PMM.Text = "";

                strLine = String.Format("+----------+----------+");
                textBoxResult_PMM.AppendText(strLine + Environment.NewLine);
                strLine = String.Format("|     X    |   F(X)   |");
                textBoxResult_PMM.AppendText(strLine + Environment.NewLine);
                strLine = String.Format("+----------+----------+");
                textBoxResult_PMM.AppendText(strLine + Environment.NewLine);

                for (int x = startStep; x <= stopStep; x++)
                {
                    strLine = String.Format("| {0,8}  | {1,8}  |", x, valueArray[x - startStep]);
                    textBoxResult_PMM.AppendText(strLine + Environment.NewLine);
                }

                strLine = String.Format("+----------+----------+");
                textBoxResult_PMM.AppendText(strLine + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены некорректные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_PMM_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт #6 | Задание Task1 | Выполнил: Понкратев М. М.", "Об исполнителе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TextBoxInt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void textBoxStopStep_PMM_TextChanged(object sender, EventArgs e)
        {

        }
    }
}