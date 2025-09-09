using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task2
{
    public partial class Form1 : Form
    {
        // Поля для элементов управления
        private MenuStrip menuStrip;
        private Panel bottomPanel;
        private Panel videoPanel;
        private Label lblTime;
        private TrackBar tbProgress;
        private Button btnPlayPause;
        private Button btnRewind;
        private Button btnStop;
        private Button btnForward;
        private Label lblVolume;
        private TrackBar tbVolume;

        private bool isPlaying = false;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load; 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.Black;

            menuStrip = new MenuStrip();
            bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 65, BackColor = SystemColors.Control };
            videoPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Black };

            var progressPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 25,
                Padding = new Padding(5, 0, 5, 0)
            };

            // Ползунок прогресса видео
            tbProgress = new TrackBar
            {
                Dock = DockStyle.Fill,
                TickStyle = TickStyle.None,
                Maximum = 100 // Максимум для перемотки
            };
            progressPanel.Controls.Add(tbProgress);

            var controlsContainer = new Panel
            {
                Dock = DockStyle.Fill
            };

            // Метка времени слева
            lblTime = new Label
            {
                Text = "--:--",
                Dock = DockStyle.Left,
                Width = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(this.Font, FontStyle.Bold)
            };

            // Кнопка Запустить
            btnPlayPause = new Button
            {
                Text = "Запустить",
                Dock = DockStyle.Left,
                Width = 150
            };

            // Кнопка Назад
            btnRewind = new Button
            {
                Text = "<<",
                Dock = DockStyle.Left,
                Width = 55
            };

            // Кнопка Стоп
            btnStop = new Button
            {
                Text = "[]",
                Font = new Font("Segoe UI Emoji", 10),
                Dock = DockStyle.Left,
                Width = 55
            };

            // Кнопка Вперед
            btnForward = new Button
            {
                Text = ">>",
                Dock = DockStyle.Left,
                Width = 55
            };

            // Ползунок громкости справа
            tbVolume = new TrackBar
            {
                Dock = DockStyle.Right,
                Width = 100,
                TickStyle = TickStyle.None,
                Maximum = 100,
                Value = 75
            };

            // Метка громкости справа
            lblVolume = new Label
            {
                Text = "Громкость",
                Dock = DockStyle.Right,
                Width = 150,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Добавляем элементы в нижний контейнер управления
            controlsContainer.Controls.Add(btnForward);
            controlsContainer.Controls.Add(btnStop);
            controlsContainer.Controls.Add(btnRewind);
            controlsContainer.Controls.Add(btnPlayPause);
            controlsContainer.Controls.Add(lblTime);

            controlsContainer.Controls.Add(tbVolume);
            controlsContainer.Controls.Add(lblVolume);

            // Добавляем главные части на нижнюю панель
            bottomPanel.Controls.Add(controlsContainer); // Панель с кнопками
            bottomPanel.Controls.Add(progressPanel);     // Панель с прогрессом

            // Создаем пункты меню
            var mediaMenu = new ToolStripMenuItem("Медиа");
            var playbackMenu = new ToolStripMenuItem("Воспроизведение");
            var audioMenu = new ToolStripMenuItem("Аудио");
            var videoMenu = new ToolStripMenuItem("Видео");
            var subtitlesMenu = new ToolStripMenuItem("Субтитры");
            var instrumentsMenu = new ToolStripMenuItem("Инструменты");
            var viewMenu = new ToolStripMenuItem("Вид");
            var helpMenu = new ToolStripMenuItem("Помощь");

            // Добавляем подпункт для примера
            mediaMenu.DropDownItems.Add("Открыть файл...");
            mediaMenu.DropDownItems.Add(new ToolStripSeparator());
            mediaMenu.DropDownItems.Add("Выход");

            // Собираем меню
            menuStrip.Items.AddRange(new ToolStripItem[] {
                mediaMenu, playbackMenu, audioMenu, videoMenu, subtitlesMenu, instrumentsMenu, viewMenu, helpMenu
            });

            this.Controls.Add(menuStrip);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(videoPanel);
            videoPanel.SendToBack();

            this.MainMenuStrip = menuStrip;

            // Кнопка Запустить/Остановить
            btnPlayPause.Click += (s, ev) =>
            {
                if (!isPlaying)
                {
                    isPlaying = true;
                    MessageBox.Show("Видео запущено");
                    btnPlayPause.Text = "Остановить";
                }
                else
                {
                    isPlaying = false;
                    MessageBox.Show("Видео остановлено");
                    btnPlayPause.Text = "Запустить";
                }
            };

            // Кнопка перемотки НАЗАД 
            btnRewind.Click += (s, ev) =>
            {
                tbProgress.Value = tbProgress.Minimum;
            };

            // Кнопка перемотки ВПЕРЕД 
            btnForward.Click += (s, ev) =>
            {
                tbProgress.Value = tbProgress.Maximum;
            };            
        }
    }
}