using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Infrastructure.Caching;

public sealed class IpAddressCache : IIpCache
{
    private const string Prefix = "ip:";
    private readonly ICache _cache;

    public IpAddressCache(ICache cache) => _cache = cache;

    public IpRecordDto? Get(string ip)
        => _cache.TryGet<IpRecordDto>(Prefix + ip, out var record) ? record : null;

    public void Set(IpRecordDto record)
        => _cache.Set(Prefix + record.Address, record);

    public void Evict(string ip) => _cache.Remove(Prefix + ip);
}
