namespace cartint_api.Services.Intermediary.Keycloack;

public interface IKeycloakTokenProvider
{
    Task<string> GetTokenAsync();
    string BaseUrl { get; }
    string Realm { get; }
}
