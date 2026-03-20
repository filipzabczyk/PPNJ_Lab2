using Lab2_PPNJ;

namespace WinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            try
            {
                int n = int.Parse(textBoxN.Text);
                int seed = int.Parse(textBoxSeed.Text);
                int capacity = int.Parse(textBoxCapacity.Text);

                if (n <=0 || capacity < 0)
                {
                    MessageBox.Show("Podaj poprawne dane.");
                    return;
                }
                Problem problem = new Problem(n, seed);
                Wynik wynik = problem.Solve(capacity);

                textBoxInstance.Text = problem.ToString();
                textBoxResult.Text = wynik.ToString();
            }
            catch
            {
                MessageBox.Show("Błąd danych wejściowych");
            }
        }
    }
}
