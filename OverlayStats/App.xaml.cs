using System.Configuration;
using System.Data;
using System.Windows;

namespace OverlayStats
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Перехватываем любые ошибки
            this.DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show(args.Exception.Message + "\n\n" + args.Exception.StackTrace,
                                "Ошибка при запуске", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true; // Не даем приложению закрыться, чтобы вы успели прочитать
            };
        }
    }

}
