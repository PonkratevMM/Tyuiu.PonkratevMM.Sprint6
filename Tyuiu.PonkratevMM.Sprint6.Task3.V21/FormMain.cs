namespace Tyuiu.PonkratevMM.Sprint6.Task3.V21
{
    public partial class FormMain : Form
    {
        private int[,] matrix = new int[5, 5]
        {
            { 26, -15, 7, 1, -4 },
            { 14, 26, 22, 17, 27 },
            { -8, 31, 22, 34, 4 },
            { -18, 16, -2, 16, 27 },
            { 5, 2, -4, 16, 15 }
        };

        public FormMain()
        {
            InitializeComponent();
        }
    }
}