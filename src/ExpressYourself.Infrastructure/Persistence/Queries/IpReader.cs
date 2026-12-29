using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence.Queries;

public sealed class IpReader(ExpressYourselfDbContext db) : IIpReader
{
    public async Task<IpRecordDto?> FindAsync(string address, CancellationToken ct)
    {
        var ip = await db.IpAddresses.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Address == address, ct);

        return ip is null ? null : new IpRecordDto(address, ip.CountryTwoLetterCode);
    }
}
