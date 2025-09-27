using Microsoft.Extensions.Configuration;

namespace Reports.Infrastructure.Secrets;

public class MockSecretProvider : ISecretProvider
{
    private readonly IConfiguration _cfg;
    public MockSecretProvider(IConfiguration cfg) => _cfg = cfg;

    public Task<string> GetSecretAsync(string secretName, CancellationToken ct = default)
    {
        // Simula Azure Key Vault: retorna do appsettings ou env var
        var value = _cfg[$"Secrets:{secretName}"]
                    ?? Environment.GetEnvironmentVariable(secretName)
                    ?? _cfg.GetConnectionString(secretName)
                    ?? throw new InvalidOperationException($"Secret '{secretName}' not found.");
        return Task.FromResult(value);
    }
}