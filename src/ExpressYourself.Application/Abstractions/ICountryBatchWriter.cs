using ExpressYourself.Domain.Entities;
namespace ExpressYourself.Application.Abstractions;
public interface ICountryBatchWriter
{
    Task AddRangeAsync(IReadOnlyList<Country> batch, CancellationToken ct);
}