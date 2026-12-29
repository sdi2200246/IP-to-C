using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence.Queries
{
    public class IpPageReader : IIpPageReader
    {
        private readonly ExpressYourselfDbContext _db;

        public IpPageReader(ExpressYourselfDbContext db)
        {
            _db = db; 
        }

        public async Task<IReadOnlyList<Ip>> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken ct = default)
        {
            return await _db.IpAddresses
                .AsNoTracking()
                .OrderBy(ip => ip.Address)
                .Skip(page * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }
    }
}
