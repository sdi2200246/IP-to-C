using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence.Queries;

public sealed class CountryReportReader : ICountryReportReader
{
    private readonly ExpressYourselfDbContext _db;

    public CountryReportReader(ExpressYourselfDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CountryInfoDto>> GetAsync(
        IReadOnlyCollection<string>? countryTwoLetterCodes, CancellationToken ct)
    {
        var q = from ip in _db.IpAddresses.AsNoTracking()
                join country in _db.Countries.AsNoTracking()
                    on ip.CountryTwoLetterCode equals country.TwoLetterCode
                select new { ip, country };

        if (countryTwoLetterCodes is not null)   // άδειο φίλτρο => κανένα αποτέλεσμα (όχι "όλες")
        {
            // Value objects ΕΚΤΟΣ του query -> IN ('GR','IT') μέσω converter.
            var codes = countryTwoLetterCodes.Select(CountryTwoLetterCode.Create).ToList();
            q = q.Where(x => codes.Contains(x.country.TwoLetterCode));
        }

        return await q
            .GroupBy(x => x.country.CountryName)
            .Select(g => new CountryInfoDto(
                g.Key,
                g.Count(),
                g.Max(x => x.ip.LastUpdatedAt)))
            .ToListAsync(ct);
    }
}