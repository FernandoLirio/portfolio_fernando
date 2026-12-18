using System.Net;
using System.Text;
using Portfolio.Services;

namespace Portfolio.Tests;

public class JsonPortfolioServiceTests
{
    [Fact]
    public async Task GetContentAsync_BuscaOArquivoUmaVezSo()
    {
        var json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "data", "portfolio.json"));
        var handler = new CountingHandler(json);
        var service = new JsonPortfolioService(new HttpClient(handler) { BaseAddress = new Uri("https://site.test/") });

        var first = await service.GetContentAsync();
        var second = await service.GetContentAsync();

        Assert.Same(first, second);
        Assert.Equal(1, handler.Calls);
        Assert.Equal("/" + JsonPortfolioService.ContentPath, handler.LastPath);
    }

    [Fact]
    public async Task GetContentAsync_FalhaQuandoOArquivoNaoExiste()
    {
        var handler = new CountingHandler(null);
        var service = new JsonPortfolioService(new HttpClient(handler) { BaseAddress = new Uri("https://site.test/") });

        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetContentAsync());
    }

    private sealed class CountingHandler(string? body) : HttpMessageHandler
    {
        public int Calls { get; private set; }
        public string? LastPath { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            LastPath = request.RequestUri?.AbsolutePath;

            var response = body is null
                ? new HttpResponseMessage(HttpStatusCode.NotFound)
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

            return Task.FromResult(response);
        }
    }
}
