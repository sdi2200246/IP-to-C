using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence.Queries;

public class CountryReader : ICountryReader
{
    private readonly ExpressYourselfDbContext _db;
    public CountryReader(ExpressYourselfDbContext db) => _db = db;

    public async Task<Country?> FindByCodeAsync(CountryTwoLetterCode code, CancellationToken ct)
        => await _db.Countries.AsNoTracking().FirstOrDefaultAsync(c => c.TwoLetterCode == code, ct);
}