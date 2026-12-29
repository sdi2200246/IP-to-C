using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.Abstractions;
public interface ICountryListReader
{
    Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken ct);
}