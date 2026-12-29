using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence.Commands;
public class CountryWriter : ICountryWriter
{
    private readonly ExpressYourselfDbContext _db;
    public CountryWriter(ExpressYourselfDbContext db) => _db = db;

    public async Task AddAsync(Country c, CancellationToken ct)
    {
        await _db.Countries.Upsert(c)
            .On(x => x.TwoLetterCode)
            .NoUpdate()
            .RunAsync(ct);
    }
}