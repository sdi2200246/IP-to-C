using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace ExpressYourself.Infrastructure.Persistence.Commands;

public class CountryBatchWriter :ICountryBatchWriter
{
    private readonly ExpressYourselfDbContext _db;
    public CountryBatchWriter(ExpressYourselfDbContext db) => _db = db;

    public async Task AddRangeAsync(IReadOnlyList<Country> batch, CancellationToken ct)
    {
        await _db.Countries.UpsertRange(batch)
            .On(x => x.TwoLetterCode)
            .NoUpdate() 
            .RunAsync(ct);
    }
}