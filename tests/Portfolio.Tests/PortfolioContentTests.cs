using System.Text.Json;
using Portfolio.Models;
using Portfolio.Services;

namespace Portfolio.Tests;

/// <summary>Garante que o conteúdo publicado está completo e que os links são válidos.</summary>
public class PortfolioContentTests
{
    private static readonly string JsonPath = Path.Combine(AppContext.BaseDirectory, "data", "portfolio.json");

    private static PortfolioContent Load()
    {
        var json = File.ReadAllText(JsonPath);
        return JsonSerializer.Deserialize<PortfolioContent>(json, JsonPortfolioService.JsonOptions)
            ?? throw new InvalidOperationException("JSON vazio.");
    }

    [Fact]
    public void Json_DeserializaComTodasAsSecoes()
    {
        var content = Load();

        Assert.False(string.IsNullOrWhiteSpace(content.Profile.Name));
        Assert.False(string.IsNullOrWhiteSpace(content.Profile.Email));
        Assert.NotEmpty(content.Profile.Highlights);
        Assert.NotEmpty(content.Projects);
        Assert.NotEmpty(content.Experiences);
        Assert.NotEmpty(content.SkillGroups);
        Assert.NotEmpty(content.Education);
    }

    [Fact]
    public void Projetos_TemExatamenteUmEmDestaque()
    {
        var content = Load();

        Assert.Single(content.Projects, p => p.Featured);
    }

    [Fact]
    public void Projetos_TodosTemTituloResumoTecnologiasELink()
    {
        foreach (var project in Load().Projects)
        {
            Assert.False(string.IsNullOrWhiteSpace(project.Title));
            Assert.False(string.IsNullOrWhiteSpace(project.Summary));
            Assert.NotEmpty(project.Stack);
            Assert.NotEmpty(project.Links);
        }
    }

    [Fact]
    public void LinksExternos_SaoHttpsAbsolutos()
    {
        var content = Load();
        var urls = content.Projects.SelectMany(p => p.Links).Select(l => l.Url)
            .Append(content.Profile.GitHub)
            .Append(content.Profile.LinkedIn);

        foreach (var url in urls)
        {
            Assert.True(Uri.TryCreate(url, UriKind.Absolute, out var uri), $"URL inválida: {url}");
            Assert.Equal(Uri.UriSchemeHttps, uri!.Scheme);
        }
    }

    [Fact]
    public void CurriculoEFoto_ArquivosExistemNoSite()
    {
        var profile = Load().Profile;
        var wwwroot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "Portfolio", "wwwroot"));

        foreach (var file in new[] { profile.ResumeUrl, profile.PhotoUrl })
        {
            Assert.True(File.Exists(Path.Combine(wwwroot, file)), $"Arquivo não encontrado: {file}");
        }
    }

    [Fact]
    public void ProjetoOnline_TemLinkDaDemoPrimeiro()
    {
        foreach (var project in Load().Projects.Where(p => p.Live))
        {
            Assert.Contains("online", project.Links[0].Label, StringComparison.OrdinalIgnoreCase);
        }
    }
}
