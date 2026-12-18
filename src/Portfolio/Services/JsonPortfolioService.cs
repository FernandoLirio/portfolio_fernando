using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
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

        // NoCache: o navegador confere com o servidor antes de usar a cópia guardada,
        // então uma atualização do JSON aparece na hora, sem esperar o cache do GitHub Pages.
        using var request = new HttpRequestMessage(HttpMethod.Get, ContentPath);
        request.SetBrowserRequestCache(BrowserRequestCache.NoCache);

        using var response = await http.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadFromJsonAsync<PortfolioContent>(JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException($"O arquivo {ContentPath} está vazio.");

        _cache = content;
        return content;
    }
}
