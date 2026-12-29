using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.Abstractions;

public interface IIpBatchRefresher
{
    Task<int> RefreshAsync(IReadOnlyList<Ip> batch, CancellationToken ct);
}