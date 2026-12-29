using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Infrastructure.Persistence.Commands;

public sealed class CachedIpWriter : IIpWriter
{
    private readonly IIpWriter _inner;
    private readonly IIpCache _cache;

    public CachedIpWriter(IIpWriter inner, IIpCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task AddAsync(Ip ip, CancellationToken ct)
    {
        await _inner.AddAsync(ip, ct);
        _cache.Set(new IpRecordDto(ip.Address, ip.CountryTwoLetterCode));
    }
}
