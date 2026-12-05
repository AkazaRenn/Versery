using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using System.Diagnostics.CodeAnalysis;
using Views;

namespace App;

public sealed partial class App: Application, Views.Interfaces.IWindowHelper {
    private readonly List<Window> windows = [];
    private MainWindow? mainWindow;

    public IHost Host { get; private set; }

    public App() {
        InitializeComponent();

        Host = Microsoft.Extensions.Hosting.Host
            .CreateDefaultBuilder()
            .ConfigureServices((context, services) => {
                Services.Configure(services);
            })
            .Build();

        Services.Provider = Host.Services;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args) {
        mainWindow = CreateWindow<MainWindow>();
        mainWindow.Activate();
        Notification.Initialize();
        Current.UnhandledException += Application_UnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
    }

    public T CreateWindow<T>() where T : Window, new() {
        var window = new T();
        windows.Add(window);
        window.Closed += Window_Closed;
        return window;
    }

    private void Window_Closed(object sender, WindowEventArgs args) {
        windows.RemoveAll(w => w == (Window)sender);
        if (ReferenceEquals(sender, mainWindow)) {
            mainWindow = null;
        }
    }

    public bool TryGetWindow(UIElement element, [NotNullWhen(true)] out Window? window) {
        window = windows.FirstOrDefault(w => w.Content.XamlRoot == element.XamlRoot);
        return window != null;
    }

    private void Application_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e) {
        mainWindow?.ShowInfoBar(e.Exception.ToString());
        e.Handled = true;
    }

    private void CurrentDomain_UnhandledException(object sender, System.UnhandledExceptionEventArgs e) {
        string details = e.ExceptionObject.ToString() ?? "Unknown exception";
        System.Diagnostics.Trace.TraceError(details);
        mainWindow?.DispatcherQueue.TryEnqueue(() => mainWindow.ShowInfoBar(details));
    }
}
