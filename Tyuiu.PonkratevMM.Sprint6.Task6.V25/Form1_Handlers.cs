using Tyuiu.PonkratevMM.Sprint6.Task6.V25.Lib;
namespace Tyuiu.PonkratevMM.Sprint6.Task6.V25
{
    public partial class Form1 : Form
    {
        private string path = "";

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask6V25.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialogTask6V25.FileName;
                textBoxIn.Text = File.ReadAllText(path);
                textBoxOut.Text = "";
                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                textBoxOut.Text = ds.CollectTextFromFile(path);
            }
            catch
            {
                MessageBox.Show("Ошибка обработки файла", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИИПб-24-1 Понкратев М. М.",
                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}