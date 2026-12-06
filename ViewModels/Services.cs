using Microsoft.Extensions.DependencyInjection;

namespace ViewModels;

public class Services: Models.Services {
    public new static void Configure(IServiceCollection services) {
        Models.Services.Configure(services);
        services.AddSingleton<MainWindow>();
    }
}
