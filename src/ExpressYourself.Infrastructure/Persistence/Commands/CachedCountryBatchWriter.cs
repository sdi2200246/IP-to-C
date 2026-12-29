using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Persistence.Commands;

public class CachedCountryBatchWriter : ICountryBatchWriter
{
    private readonly ICountryBatchWriter _inner;
    private readonly ICountryCache _cache;

    public CachedCountryBatchWriter(ICountryBatchWriter inner, ICountryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task AddRangeAsync(IReadOnlyList<Country> batch, CancellationToken ct)
    {
        await _inner.AddRangeAsync(batch, ct);
        foreach(var c in batch)
            _cache.Set(c);
    }
}