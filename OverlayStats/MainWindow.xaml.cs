using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace OverlayStats
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private OverlayStatsCollector _overlayCollector;
        private DispatcherTimer _timer;
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnWindowLoaded;
            Closed += OnWindowClosed;
            try
            {
                var uri = new Uri("pack://application:,,,/OverlayStats;component/eat.ico");
                var bitmap = new System.Windows.Media.Imaging.BitmapImage(uri);
                TrayIcon.IconSource = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки иконки: " + ex.Message, "Упс");
            }
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            IntPtr hwnd = new WindowInteropHelper(this).Handle;

            int extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);

            SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle | WS_EX_TRANSPARENT);

            _overlayCollector = new OverlayStatsCollector();

            // Настройка таймера для обновления данных каждые 2 секунды
            _timer = new DispatcherTimer
            {
                Interval = System.TimeSpan.FromSeconds(2)
            };
            _timer.Tick += UpdateSensors;
            _timer.Start();
        }

        private void UpdateSensors(object sender, System.EventArgs e)
        {
            _overlayCollector.Update(); // Обновляем данные с датчиков

            var cpuTemp = _overlayCollector.GetCpuTemperature();
            var gpuTemp = _overlayCollector.GetGpuTemperature();
            var gpuHotspotTemp = _overlayCollector.GetHotspotTemperature();

            // Обновляем текст в UI
            if (cpuTemp < 71)
            {
                CpuTempText.Foreground = Brushes.White;
                CpuTempText.Text = $"CPU: {(cpuTemp.HasValue ? $"{cpuTemp:F0}°C" : "N/A")}";
            }
            else if (cpuTemp < 81)
            {
                CpuTempText.Foreground = Brushes.Yellow;
                CpuTempText.Text = $"CPU: {(cpuTemp.HasValue ? $"{cpuTemp:F0}°C" : "N/A")}";
            }
            else
            {
                CpuTempText.Foreground = Brushes.Red;
                CpuTempText.Text = $"CPU: {(cpuTemp.HasValue ? $"{cpuTemp:F0}°C" : "N/A")}";
            }

            if (gpuTemp < 71)
            {
                GpuTempText.Foreground = Brushes.White;
                GpuTempText.Text = $"GPU: {(gpuTemp.HasValue ? $"{gpuTemp:F0}°C" : "N/A")}";
            }
            else if (cpuTemp < 81)
            {
                GpuTempText.Foreground = Brushes.Yellow;
                GpuTempText.Text = $"GPU: {(gpuTemp.HasValue ? $"{gpuTemp:F0}°C" : "N/A")}";
            }
            else
            {
                GpuTempText.Foreground = Brushes.Red;
                GpuTempText.Text = $"GPU: {(gpuTemp.HasValue ? $"{gpuTemp:F0}°C" : "N/A")}";
            }

            if (gpuHotspotTemp < 83)
            {
                HotspotTempText.Foreground = Brushes.White;
                HotspotTempText.Text = $"GPU Hotspot: {(gpuHotspotTemp.HasValue ? $"{gpuHotspotTemp:F0}°C" : "N/A")}";
            }
            else if (gpuHotspotTemp < 93)
            {
                HotspotTempText.Foreground = Brushes.Yellow;
                HotspotTempText.Text = $"GPU Hotspot: {(gpuHotspotTemp.HasValue ? $"{gpuHotspotTemp:F0}°C" : "N/A")}";
            }
            else
            {
                HotspotTempText.Foreground = Brushes.Red;
                HotspotTempText.Text = $"GPU Hotspot: {(gpuHotspotTemp.HasValue ? $"{gpuHotspotTemp:F0}°C" : "N/A")}";
            }
            
            // Добавьте другие TextBlock'и для GPU и т.д.
        }

        private void OnWindowClosed(object sender, System.EventArgs e)
        {
            _timer?.Stop();
            _overlayCollector?.Close();
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}