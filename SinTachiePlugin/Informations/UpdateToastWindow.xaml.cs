using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace SinTachiePlugin.Informations
{
    public partial class UpdateToastWindow : Window
    {
        readonly string releaseUrl;
        readonly DispatcherTimer autoCloseTimer;

        public UpdateToastWindow(string latestVersion, string currentVersion, string releaseUrl)
        {
            InitializeComponent();
            this.releaseUrl = releaseUrl;

            TitleText.Text = $"{PluginInfo.Title} アップデート通知";
            MessageText.Text = $"新しいバージョンが公開されています。\n最新: {latestVersion}  (現在: {currentVersion})";

            autoCloseTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(20)
            };
            autoCloseTimer.Tick += (_, _) =>
            {
                autoCloseTimer.Stop();
                Close();
            };

            Loaded += OnLoaded;
            Closed += (_, _) => autoCloseTimer.Stop();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var workArea = SystemParameters.WorkArea;
            Left = workArea.Right - ActualWidth - 12;
            Top = workArea.Bottom - ActualHeight - 12;
            autoCloseTimer.Start();
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(releaseUrl))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(releaseUrl) { UseShellExecute = true });
                }
                catch
                {
                }
            }
            Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
