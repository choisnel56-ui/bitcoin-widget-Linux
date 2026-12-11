using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Threading;
using Widgets;

namespace BitcoinWidget;

public partial class MainWindow : Window
{
    private static readonly HttpClient Http = CreateClient();
    private static readonly IBrush UpBrush = new ImmutableSolidColorBrush(Color.Parse("#FFB347"));
    private static readonly IBrush DownBrush = new ImmutableSolidColorBrush(Color.Parse("#FF7A7F"));

    private readonly WidgetChrome _chrome;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(60) };
    private double[] _prices = [];
    private int _tick;
    private bool _busy;

    public MainWindow()
    {
        InitializeComponent();
        _chrome = new WidgetChrome(this, Root, Zoom, "BitcoinWidget", "bitcoin-widget",
            "Widget Bitcoin", "Cours du Bitcoin en direct", defaultTop: 12)
        {
            PinButton = PinBtn, TopmostItem = MenuTopmost, StartupItem = MenuStartup,
            ShowError = msg => Updated.Text = msg,
        };
        _chrome.Attach();
        ApplyCurrencyMenu();

        Chart.SizeChanged += (_, _) => DrawChart();
        // Le graphique est rechargé toutes les 5 minutes, le cours toutes les minutes.
        _timer.Tick += async (_, _) => await Refresh(chart: ++_tick % 5 == 0);
        Opened += async (_, _) =>
        {
            await Refresh(chart: true);
            _timer.Start();
            if (WidgetChrome.CapturePath is { } png) _ = _chrome.CaptureAndQuit(png, 1500);
        };
        Closing += (_, _) => _timer.Stop();
    }

    private string Currency => _chrome.Get("devise", "eur") == "usd" ? "usd" : "eur";

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        c.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("bitcoin-widget-linux",
            typeof(MainWindow).Assembly.GetName().Version?.ToString(3) ?? "1.0"));
        c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return c;
    }

    // ---------- Données CoinGecko ----------

    private async Task Refresh(bool chart)
    {
        if (_busy) return;
        _busy = true;
        var cur = Currency;
        try
        {
            using (var doc = JsonDocument.Parse(await Http.GetStringAsync(
                       $"https://api.coingecko.com/api/v3/coins/markets?vs_currency={cur}&ids=bitcoin")))
            {
                var m = doc.RootElement[0];
                Price.Text = Fmt(m.GetProperty("current_price").GetDouble(), cur);
                var pc = m.TryGetProperty("price_change_percentage_24h", out var p) && p.ValueKind == JsonValueKind.Number ? p.GetDouble() : 0;
                Change.Text = (pc >= 0 ? "▲ " : "▼ ") + Math.Abs(pc).ToString("0.00") + " % 24 h";
                Change.Foreground = pc >= 0 ? UpBrush : DownBrush;
                ToolTip.SetTip(Root, $"Haut 24 h : {Fmt(Num(m, "high_24h"), cur)}\nBas 24 h : {Fmt(Num(m, "low_24h"), cur)}");
            }
            if (chart)
            {
                using var doc = JsonDocument.Parse(await Http.GetStringAsync(
                    $"https://api.coingecko.com/api/v3/coins/bitcoin/market_chart?vs_currency={cur}&days=1"));
                _prices = doc.RootElement.GetProperty("prices").EnumerateArray()
                    .Select(pt => pt[1].GetDouble()).ToArray();
                DrawChart();
            }
            Updated.Text = $"Mis à jour à {DateTime.Now:HH:mm} · CoinGecko";
        }
        catch (Exception ex)
        {
            LogError(ex);
            Updated.Text = "Hors ligne · nouvel essai dans 1 min";
        }
        finally { _busy = false; }
    }

    private static double Num(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : double.NaN;

    /// <summary>« 84 512 € » ou « 91 234 $ », comme la version Windows.</summary>
    private static string Fmt(double v, string cur) =>
        double.IsNaN(v) ? "—" : v.ToString("N0") + (cur == "usd" ? " $" : " €");

    private static void LogError(Exception ex)
    {
        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BitcoinWidget");
            Directory.CreateDirectory(dir);
            var log = Path.Combine(dir, "error.log");
            if (File.Exists(log) && new FileInfo(log).Length > 200_000) File.Delete(log);
            File.AppendAllText(log, $"{DateTime.Now:s} {ex.GetType().Name}: {ex.Message}\n");
        }
        catch { /* journal non critique */ }
    }

    // ---------- Graphique ----------

    private void DrawChart()
    {
        double w = Chart.Bounds.Width, h = Chart.Bounds.Height;
        if (_prices.Length < 2 || w <= 0 || h <= 0) { Line.Data = null; Area.Data = null; return; }
        double mn = _prices.Min(), mx = _prices.Max(), rng = mx > mn ? mx - mn : 1;
        Point P(int i) => new(i / (double)(_prices.Length - 1) * w, 2 + (1 - (_prices[i] - mn) / rng) * (h - 4));

        var line = new StreamGeometry();
        using (var g = line.Open())
        {
            g.BeginFigure(P(0), false);
            for (int i = 1; i < _prices.Length; i++) g.LineTo(P(i));
            g.EndFigure(false);
        }
        var area = new StreamGeometry();
        using (var g = area.Open())
        {
            g.BeginFigure(P(0), true);
            for (int i = 1; i < _prices.Length; i++) g.LineTo(P(i));
            g.LineTo(new Point(w, h));
            g.LineTo(new Point(0, h));
            g.EndFigure(true);
        }
        Line.Data = line;
        Area.Data = area;
    }

    // ---------- Menu ----------

    private void ApplyCurrencyMenu()
    {
        MenuEur.IsChecked = Currency == "eur";
        MenuUsd.IsChecked = Currency == "usd";
    }

    private async void SetCurrency(string cur)
    {
        _chrome.Set("devise", cur);
        ApplyCurrencyMenu();
        Price.Text = "…";
        await Refresh(chart: true);
    }

    private void OnEur(object? sender, RoutedEventArgs e) => SetCurrency("eur");
    private void OnUsd(object? sender, RoutedEventArgs e) => SetCurrency("usd");
    private async void OnRefresh(object? sender, RoutedEventArgs e) => await Refresh(chart: true);
    private void OnToggleTopmost(object? sender, RoutedEventArgs e) => _chrome.ToggleTopmost();
    private void OnOpacity(object? sender, RoutedEventArgs e) => _chrome.SetOpacity(sender);
    private void OnToggleStartup(object? sender, RoutedEventArgs e) => _chrome.ToggleStartup();
    private void OnMinimize(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void OnQuit(object? sender, RoutedEventArgs e) => Close();
}
