# Portfólio · Fernando Lirio Melo

Site pessoal feito em **C# com Blazor WebAssembly (.NET 10)**.

## Como está organizado

```
src/Portfolio/
  Models/                  records com o formato do conteúdo
  Services/                IPortfolioService e a implementação que lê o JSON
  Components/              cabeçalho, hero, cartão de projeto, ícones
  Pages/Home.razor         página única com todas as seções
  wwwroot/data/portfolio.json   TODO o texto do site (editar aqui)
  wwwroot/css/app.css      estilos (modo claro e escuro automáticos)
tests/Portfolio.Tests/     testes xUnit do conteúdo e do serviço
.github/workflows/         testes + publicação no GitHub Pages
```

Para mudar textos, projetos ou experiências, edite só o `portfolio.json`. Os testes conferem se o arquivo continua válido.

## Rodar localmente

```powershell
dotnet run --project src/Portfolio --urls http://localhost:5180
```

## Testes

```powershell
dotnet test
```

## Publicação

O workflow `deploy.yml` roda os testes e publica o site no GitHub Pages a cada push na `main`.
O site fica em `https://fernandolirio.github.io/portfolio_fernando/`. O workflow ajusta o `<base href>` para o nome do repositório automaticamente.
Em Settings → Pages, escolha **GitHub Actions** como fonte.
