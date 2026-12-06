using Microsoft.Extensions.DependencyInjection;

namespace Views;

public class Services: ViewModels.Services {
    public new static void Configure(IServiceCollection services) {
        ViewModels.Services.Configure(services);
        services.AddSingleton<MainWindow>();
    }
}
