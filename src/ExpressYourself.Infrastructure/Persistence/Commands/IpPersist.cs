using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
namespace ExpressYourself.Infrastructure.Persistence.Commands;

public class IpAdressPersistence : IIpAdressPersistence
{
    private readonly ExpressYourselfDbContext _db;
    public IpAdressPersistence(ExpressYourselfDbContext db)
    {
        _db = db;
    }
    public async Task Persist(Ip ip, CancellationToken ct)
    {
        // Upsert: a simultaneous request may have saved this IP already; keep that row.
        await _db.IpAddresses.Upsert(ip)
            .On(x => x.Address)
            .NoUpdate()
            .RunAsync(ct);
    }
}