using Portfolio.Models;

namespace Portfolio.Services;

public interface IPortfolioService
{
    Task<PortfolioContent> GetContentAsync(CancellationToken cancellationToken = default);
}
