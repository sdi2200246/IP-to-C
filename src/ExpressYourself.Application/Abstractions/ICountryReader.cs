using ExpressYourself.Domain.Values;
using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.Abstractions;

public interface ICountryReader
{
    Task<Country?> FindByCodeAsync(CountryTwoLetterCode code, CancellationToken ct);
}