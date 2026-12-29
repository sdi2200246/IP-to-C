using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using MediatR;

namespace ExpressYourself.Application.Reports;

public sealed class CountryReportQueryHandler
    : IRequestHandler<CountryReportQuery, IReadOnlyList<CountryInfoDto>>
{
    private readonly ICountryReportReader _reportReader;

    public CountryReportQueryHandler(ICountryReportReader reportReader)
    {
        _reportReader = reportReader;
    }

    public Task<IReadOnlyList<CountryInfoDto>> Handle(
        CountryReportQuery request, CancellationToken ct)
        => _reportReader.GetAsync(Normalize(request.CountryCodes), ct);

    // null -> null (όλες). Αλλιώς: trim / upper / 2 γράμματα / distinct.
    private static IReadOnlyCollection<string>? Normalize(IReadOnlyCollection<string>? codes)
    {
        if (codes is null) return null;

        return codes
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim().ToUpperInvariant())
            .Where(c => c.Length == 2 && c.All(char.IsAsciiLetterUpper))
            .Distinct()
            .ToList();
    }
}