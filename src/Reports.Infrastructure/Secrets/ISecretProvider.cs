namespace Reports.Infrastructure.Secrets;

public interface ISecretProvider
{
    Task<string> GetSecretAsync(string secretName, CancellationToken ct = default);
}
