using System.Diagnostics;

namespace timer3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        private Stopwatch sw = new Stopwatch();

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            timer1.Interval = 50;
            sw.Start(); timer1.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            sw.Stop(); timer1.Stop();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblCrono.Text = sw.Elapsed.ToString(@"mm\:ss\.ff");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblCrono.Text = "00:00:00";
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            sw.Reset();
            lblCrono.Text = "00:00:00";
            timer1.Stop();
        }
    }
}
