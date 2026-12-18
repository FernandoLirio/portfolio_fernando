using System.Net.Http.Json;
using System.Text.Json;
using Portfolio.Models;

namespace Portfolio.Services;

/// <summary>Lê o conteúdo do portfólio do arquivo JSON estático e guarda o resultado em memória.</summary>
public sealed class JsonPortfolioService(HttpClient http) : IPortfolioService
{
    public const string ContentPath = "data/portfolio.json";

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private PortfolioContent? _cache;

    public async Task<PortfolioContent> GetContentAsync(CancellationToken cancellationToken = default)
    {
        if (_cache is not null)
        {
            return _cache;
        }

        var content = await http.GetFromJsonAsync<PortfolioContent>(ContentPath, JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException($"O arquivo {ContentPath} está vazio.");

        _cache = content;
        return content;
    }
}
