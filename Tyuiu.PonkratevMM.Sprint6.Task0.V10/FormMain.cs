using Tyuiu.PonkratevMM.Sprint6.Task0.V10.Lib;

namespace Tyuiu.PonkratevMM.Sprint6.Task0.V10
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_PMM_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int x = Convert.ToInt32(textBoxX_PMM.Text);
                double result = ds.Calculate(x);
                textBoxResult_PMM.Text = result.ToString("0.000");
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_PMM_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Спринт #6 | Задание Task0 | Выполнил: Понкратев М. М.", "Об исполнителе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TextBoxX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }
    }
}