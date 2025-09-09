using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;

namespace Task3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer; // Таймер для обновления интерфейса
        private bool isDragging = false; // Флаг перемотки слайдера мышью

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация таймера
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            // Привязка событий к кнопкам
            btnPlayPause.Click += BtnPlayPause_Click;
            btnStop.Click += BtnStop_Click;

            btnRewind.Click += BtnRewind_Click;
            btnForward.Click += BtnForward_Click;

            // Привязываем громкость MediaElement к слайдеру громкости
            mediaPlayer.Volume = tbVolume.Value;
        }

        // Обработчик таймера
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer.Source != null && mediaPlayer.NaturalDuration.HasTimeSpan && !isDragging)
            {
                // Обновляем позицию слайдера
                tbProgress.Value = mediaPlayer.Position.TotalSeconds;

                // Обновляем метку времени
                lblTime.Text = String.Format("{0:mm\\:ss} / {1:mm\\:ss}",
                    mediaPlayer.Position, mediaPlayer.NaturalDuration.TimeSpan);
            }
        }

        // Кнопка "Открыть файл..."
        private void MenuOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Медиафайлы (*.mp4;*.wmv)|*.mp4;*.wmv|Все файлы (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                mediaPlayer.Source = new Uri(openFileDialog.FileName);
                mediaPlayer.Play();
                btnPlayPause.Content = "Пауза";
                timer.Start();
            }
        }

        // Кнопка "Запустить/Пауза"
        private void BtnPlayPause_Click(object sender, RoutedEventArgs e)
        {
            if (mediaPlayer.Source == null) return;

            if (mediaPlayer.IsLoaded && mediaPlayer.CanPause)
            {
                if (btnPlayPause.Content.ToString() == "Пауза")
                {
                    mediaPlayer.Pause();
                    btnPlayPause.Content = "Запустить";
                    timer.Stop();
                }
                else
                {
                    mediaPlayer.Play();
                    btnPlayPause.Content = "Пауза";
                    timer.Start();
                }
            }
        }

        // Кнопка "Стоп"
        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            if (mediaPlayer.Source == null) return;

            mediaPlayer.Stop();
            btnPlayPause.Content = "Запустить";
            timer.Stop();
            tbProgress.Value = 0; // Сброс слайдера
            lblTime.Text = "--:--";
        }

        // Кнопка "Перемотать в начало"
        private void BtnRewind_Click(object sender, RoutedEventArgs e)
        {
            if (mediaPlayer.Source != null)
            {
                // Устанавливаем позицию на ноль
                mediaPlayer.Position = TimeSpan.Zero;
                // Обновляем ползунок вручную
                tbProgress.Value = 0;
            }
        }

        // Кнопка "Перемотать в конец"
        private void BtnForward_Click(object sender, RoutedEventArgs e)
        {
            if (mediaPlayer.Source != null && mediaPlayer.NaturalDuration.HasTimeSpan)
            {
                mediaPlayer.Position = mediaPlayer.NaturalDuration.TimeSpan;
                tbProgress.Value = mediaPlayer.Position.TotalSeconds;
            }
        }

        // Изменение громкости
        private void TbVolume_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            mediaPlayer.Volume = tbVolume.Value;
        }

        // Когда пользователь зажимает кнопку мыши на слайдере
        private void TbProgress_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (mediaPlayer.Source != null)
            {
                isDragging = true;
                timer.Stop();
            }
        }

        // Когда пользователь отпускает кнопку мыши
        private void TbProgress_PreviewMouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (mediaPlayer.Source != null && isDragging)
            {
                mediaPlayer.Position = TimeSpan.FromSeconds(tbProgress.Value);
                timer.Start();
                isDragging = false;
            }
        }

        // Обновление слайдера прогресса при открытии нового видео
        private void mediaPlayer_MediaOpened(object sender, RoutedEventArgs e)
        {
            if (mediaPlayer.NaturalDuration.HasTimeSpan)
            {
                tbProgress.Maximum = mediaPlayer.NaturalDuration.TimeSpan.TotalSeconds;
            }
        }
    }
}