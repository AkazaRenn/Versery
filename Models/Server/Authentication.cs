using Models.DataPersistence;
using Models.Server.Entities;
using Models.Utilities;
using Refit;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Models.Server;

public sealed partial class Authentication {
    private const string scopes = "read write push";
    private const string redirectUri = "urn:ietf:wg:oauth:2.0:oob";
    private static readonly Regex oAuthRegex = OAuthRegex();

    private readonly string instance;
    private readonly IAppsApi apps;
    private readonly IOauthApi oAuth;
    private readonly Models.Client client = Services.Get<Models.Client>();

    public Authentication(string instance) {
        this.instance = instance;
        var httpClient = new HttpClient() {
            BaseAddress = new Uri($"https://{instance}"),
        };
        var refitSettings = Services.Get<RefitSettings>();
        apps = RestService.ForGenerated<IAppsApi>(httpClient, refitSettings);
        oAuth = RestService.ForGenerated<IOauthApi>(httpClient, refitSettings);
    }

    public async Task<string> OAuthUrl() {
        var appRegistration = await GetOrCreateAppRegistration();
        return BuildOAuthUrl(instance, appRegistration);
    }

    public async Task CheckSignInUrl(string url) {
        var match = oAuthRegex.Match(url);
        if (match.Success) {
            var code = match.Groups[1].Value;
            var appRegistration = GetStoredAppRegistration() ?? throw new InvalidOperationException("The app must be registered before you can connect");

            var auth = await oAuth.PostOauthToken(new PostOauthTokenRequest(
                clientId: appRegistration.ClientId,
                clientSecret: appRegistration.ClientSecret,
                code: code,
                codeVerifier: null,
                grantType: "authorization_code",
                redirectUri: redirectUri,
                scope: scopes
            ));
            await client.NewUser(instance, auth.AccessToken);
        }
    }

    private CredentialApplication? GetStoredAppRegistration() {
        var appRegistrationJson = Credentials.GetAppRegistration(instance);
        if (string.IsNullOrWhiteSpace(appRegistrationJson)) {
            return null;
        }

        return JsonSerializer.Deserialize(appRegistrationJson, MastodonAPISerializerContext.Default.CredentialApplication);
    }

    private async Task<CredentialApplication> GetOrCreateAppRegistration() {
        var storedAppRegistration = GetStoredAppRegistration();
        if (storedAppRegistration is not null) {
            return storedAppRegistration;
        }

        var newAppRegistration = await apps.CreateApp(new CreateAppRequest(
            clientName: Constants.AppName,
            redirectUris: [new Uri(redirectUri)],
            scopes: scopes,
            website: Constants.ProjectLink
        ));

        Credentials.AddAppRegistration(instance, JsonSerializer.Serialize(newAppRegistration, MastodonAPISerializerContext.Default.CredentialApplication));
        return newAppRegistration;
    }

    private static string BuildOAuthUrl(string instance, CredentialApplication credentialApplication, string redirectUri = redirectUri) {
        if (string.IsNullOrWhiteSpace(instance)) {
            throw new InvalidOperationException("The instance must be set before you can connect");
        }

        var queryParameters = new Dictionary<string, string> {
            ["response_type"] = "code",
            ["client_id"] = credentialApplication.ClientId,
            ["scope"] = scopes,
            ["redirect_uri"] = redirectUri
        };

        var builder = new UriBuilder($"https://{instance}/oauth/authorize") {
            Query = string.Join("&", queryParameters.Select(parameter =>
                $"{Uri.EscapeDataString(parameter.Key)}={Uri.EscapeDataString(parameter.Value)}"))
        };

        return builder.Uri.ToString();
    }

    [GeneratedRegex(@"/oauth/authorize/native\?code=([a-zA-Z0-9_-]+)", RegexOptions.Compiled)]
    private static partial Regex OAuthRegex();
}
