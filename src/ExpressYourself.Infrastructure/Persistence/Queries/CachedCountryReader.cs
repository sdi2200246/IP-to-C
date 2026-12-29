using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Persistence.Queries;

public sealed class CachedCountryReader : ICountryReader
{
    private readonly ICountryReader _inner;
    private readonly ICountryCache _cache;

    public CachedCountryReader(ICountryReader inner, ICountryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<Country?> FindByCodeAsync(CountryTwoLetterCode code, CancellationToken ct)
    {
        var cached = _cache.Get(code);
        if (cached is not null)
            return cached;

        var country = await _inner.FindByCodeAsync(code, ct);
        if (country is not null)
            _cache.Set(country);

        return country;
    }
}