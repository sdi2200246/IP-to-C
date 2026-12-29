using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Application.Abstractions;

namespace ExpressYourself.Infrastructure.Persistence.Commands
{
    public class IpBatchWriter :IIpBatchWriter
    {
        private readonly ExpressYourselfDbContext _db;
        public IpBatchWriter(ExpressYourselfDbContext db)
        {
            _db = db;
        }
        public async Task UpdateRangeAsync(IReadOnlyList<Ip> batch,CancellationToken ct)
        {
            _db.IpAddresses.UpdateRange(batch);
            await _db.SaveChangesAsync(ct);
        }
    }
}