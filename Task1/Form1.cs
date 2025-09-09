namespace Task1
{
    public partial class Form1 : Form
    {
        bool isPlaying = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            trackBar1.Value = trackBar1.Minimum;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            trackBar1.Value = trackBar1.Maximum;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!isPlaying)
            {
                isPlaying = true;
                MessageBox.Show("Видео запущено");
                button1.Text = "Остановить";

            }
            else
            {
                isPlaying = false;
                MessageBox.Show("Видео остановлено");
                button1.Text = "Запустить";
            }
        }
    }
}
