using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows;
using System.Windows.Input;
using Application = System.Windows.Application;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using KeyEventHandler = System.Windows.Input.KeyEventHandler;

namespace SinTachiePlugin.Informations
{
    internal static class UpdateChecker
    {
        const string LatestReleaseApiUrl = "https://api.github.com/repos/sinBetaKun/SinTachiePlugin/releases/latest";
        const string ReleasesPageUrl = "https://github.com/sinBetaKun/SinTachiePlugin/releases";
        static readonly TimeSpan CheckInterval = TimeSpan.FromHours(1);
        static readonly Key[] KonamiSequence =
        [
            Key.Up, Key.Up, Key.Down, Key.Down,
            Key.Left, Key.Right, Key.Left, Key.Right,
            Key.B, Key.A
        ];

        static readonly HttpClient httpClient = CreateHttpClient();
        static int started = 0;
        static int konamiRegistered = 0;
        static int konamiIndex = 0;
        static string? lastNotifiedTag;

        static HttpClient CreateHttpClient()
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("SinTachiePlugin", "1.0"));
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            return client;
        }

        public static void StartMonitoring()
        {
            RegisterKonamiCommandListener();

            if (Interlocked.Exchange(ref started, 1) != 0)
                return;

            _ = Task.Run(MonitorLoopAsync);
        }

        static void RegisterKonamiCommandListener()
        {
            if (Interlocked.Exchange(ref konamiRegistered, 1) != 0)
                return;

            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null)
                return;

            dispatcher.BeginInvoke(() =>
            {
                EventManager.RegisterClassHandler(
                    typeof(Window),
                    UIElement.PreviewKeyDownEvent,
                    new KeyEventHandler(OnWindowPreviewKeyDown),
                    handledEventsToo: true);
            });
        }

        static void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.IsRepeat)
                return;

            if (e.Key == KonamiSequence[konamiIndex])
            {
                konamiIndex++;
                if (konamiIndex >= KonamiSequence.Length)
                {
                    konamiIndex = 0;
                    ShowTestToast();
                }
            }
            else if (e.Key == Key.Up)
            {
                // ↑が連続した入力（↑↑↑↓↓...）でも途中から再マッチできるようにする
                konamiIndex = konamiIndex == 2 ? 2 : 1;
            }
            else
            {
                konamiIndex = 0;
            }
        }

        public static void ShowTestToast()
        {
            ShowToast("v9.9.9.9 (テスト)", PluginInfo.Version, ReleasesPageUrl);
        }

        static async Task MonitorLoopAsync()
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(5));
                await CheckOnceAsync();

                using var timer = new PeriodicTimer(CheckInterval);
                while (await timer.WaitForNextTickAsync())
                {
                    await CheckOnceAsync();
                }
            }
            catch
            {
                // バックグラウンド監視の例外は握りつぶしてホストアプリに影響を与えない
            }
        }

        public static async Task CheckOnceAsync()
        {
            try
            {
                using var response = await httpClient.GetAsync(LatestReleaseApiUrl);
                if (!response.IsSuccessStatusCode)
                    return;

                string json = await response.Content.ReadAsStringAsync();
                var obj = JObject.Parse(json);
                string? tagName = obj["tag_name"]?.ToString();
                string? htmlUrl = obj["html_url"]?.ToString();
                bool isDraft = obj["draft"]?.Value<bool>() ?? false;
                bool isPrerelease = obj["prerelease"]?.Value<bool>() ?? false;

                if (isDraft || isPrerelease || string.IsNullOrWhiteSpace(tagName) || string.IsNullOrWhiteSpace(htmlUrl))
                    return;

                if (string.Equals(lastNotifiedTag, tagName, StringComparison.OrdinalIgnoreCase))
                    return;

                if (!TryParseVersion(tagName, out Version? latestVersion))
                    return;

                if (!TryParseVersion(PluginInfo.Version, out Version? currentVersion))
                    return;

                if (latestVersion > currentVersion)
                {
                    lastNotifiedTag = tagName;
                    ShowToast(tagName, PluginInfo.Version, htmlUrl);
                }
            }
            catch
            {
            }
        }

        static bool TryParseVersion(string raw, out Version? version)
        {
            version = null;
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            string trimmed = raw.Trim().TrimStart('v', 'V');
            int hyphenIndex = trimmed.IndexOf('-');
            if (hyphenIndex > 0)
                trimmed = trimmed[..hyphenIndex];

            if (!Version.TryParse(trimmed, out var parsed))
                return false;

            // 未指定の Build/Revision (-1) を 0 に揃えて桁数違いのバージョンを比較可能にする
            version = new Version(
                Math.Max(0, parsed.Major),
                Math.Max(0, parsed.Minor),
                Math.Max(0, parsed.Build),
                Math.Max(0, parsed.Revision));
            return true;
        }

        static void ShowToast(string latestVersion, string currentVersion, string releaseUrl)
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null)
                return;

            dispatcher.BeginInvoke(() =>
            {
                try
                {
                    var toast = new UpdateToastWindow(latestVersion, currentVersion, releaseUrl);
                    toast.Show();
                }
                catch
                {
                }
            });
        }
    }
}
