using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.Abstractions;

public interface ICountryWriter
{
    Task AddAsync(Country c , CancellationToken ct);
}