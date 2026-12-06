using Microsoft.Extensions.DependencyInjection;
using Models.DataPersistence;
using Models.Server.Entities;
using Models.Utilities;
using Refit;

namespace Models;

public class Services {
    public static void Configure(IServiceCollection services) {
        services.AddSingleton<HttpClient>(sp => {
            var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd($"{Constants.AppName}/{Constants.AppVersionString} (+{Constants.ProjectLink})");
            return client;
        });
        services.AddSingleton<Client>();
        services.AddSingleton<Settings>();
        services.AddSingleton<RefitSettings>(sp => {
            return new() {
                ContentSerializer = new SystemTextJsonContentSerializer(MastodonAPISerializerContext.Default.Options),
            };
        });
    }

    public static IServiceProvider Provider { private get; set; } = null!;
    public static T Get<T>() where T : notnull {
        return Provider.GetRequiredService<T>();
    }
}
