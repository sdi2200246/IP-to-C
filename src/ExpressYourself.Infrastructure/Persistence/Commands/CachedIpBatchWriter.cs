using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Infrastructure.Persistence.Commands
{
    public class CachedIpBatchWriter : IIpBatchWriter
    {
        private readonly IIpBatchWriter _inner;
        private readonly IIpCache _cache;

        public CachedIpBatchWriter(IIpBatchWriter inner, IIpCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task UpdateRangeAsync(IReadOnlyList<Ip> batch, CancellationToken ct)
        {
            await _inner.UpdateRangeAsync(batch, ct);
            foreach(var ip in batch)
                _cache.Evict(ip.Address);
        }
    }
}