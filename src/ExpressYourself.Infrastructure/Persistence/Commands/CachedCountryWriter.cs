using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Persistence.Commands;

public sealed class CachedCountryWriter : ICountryWriter
{
    private readonly ICountryWriter _inner;
    private readonly ICountryCache _cache;

    public CachedCountryWriter(ICountryWriter inner, ICountryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task AddAsync(Country country, CancellationToken ct)
    {
        await _inner.AddAsync(country, ct);
        _cache.Set(country); // μπαίνει στο cache αμέσως, ο finder κάνει hit μετά
    }
}