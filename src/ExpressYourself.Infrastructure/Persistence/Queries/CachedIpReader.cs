using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Infrastructure.Persistence.Queries;

public sealed class CachedIpReader : IIpReader
{
    private readonly IIpReader _inner;
    private readonly IIpCache _cache;

    public CachedIpReader(IIpReader inner, IIpCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<IpRecordDto?> FindAsync(string address, CancellationToken ct)
    {
        var cached = _cache.Get(address);
        if (cached is not null)
            return cached;

        var record = await _inner.FindAsync(address, ct);
        if (record is not null)
            _cache.Set(record);

        return record;
    }
}
