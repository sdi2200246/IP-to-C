using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using MediatR;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;


namespace ExpressYourself.Application.Queries;

public sealed class LookupIpQueryHandler : IRequestHandler<LookupIpQuery, IpInfoDto>
{
    private readonly IIpSource _ipSource;
    private readonly IIpReader _ipReader;
    private readonly IIpWriter _ipWriter;
    private readonly ICountryReader _countryReader;
    private readonly ICountryWriter _countryWriter;

    public LookupIpQueryHandler(
        IIpSource ipSource,
        IIpWriter ipWriter,
        IIpReader ipReader,
        ICountryReader countryReader,
        ICountryWriter countryWriter)
    {
        _ipSource = ipSource;
        _ipWriter = ipWriter;
        _ipReader = ipReader;
        _countryReader = countryReader;
        _countryWriter = countryWriter;
    }

    public async Task<IpInfoDto> Handle(LookupIpQuery query, CancellationToken ct)
    {
        var ipQuery = query.Address;

        var storedIp = await _ipReader.FindAsync(ipQuery, ct);
        if (storedIp is not null)
        {
            var storedCountry = storedIp.CountryCode is { } code
                ? await _countryReader.FindByCodeAsync(code, ct)
                : null;
            return ToDto(ipQuery, storedCountry);
        }

        var resolvedIp = await _ipSource.LookupAsync(ipQuery, ct);

        if (resolvedIp.TwoLetterCode is null)
        {
            // Saved without a country; the refresh job fills it in once ip2c knows it.
            await _ipWriter.AddAsync(Ip.Create(ipQuery, null), ct);
            return resolvedIp;
        }

        var countryCode = CountryTwoLetterCode.Create(resolvedIp.TwoLetterCode);
        var country = await _countryReader.FindByCodeAsync(countryCode, ct);

        if (country is null)
        {
            country = Country.Create(resolvedIp.TwoLetterCode, resolvedIp.ThreeLetterCode!, resolvedIp.CountryName!);
            await _countryWriter.AddAsync(country, ct);
        }

        var newIp = Ip.Create(resolvedIp.Address, countryCode);
        await _ipWriter.AddAsync(newIp, ct);
        return ToDto(ipQuery, country);
    }

    private static IpInfoDto ToDto(string address, Country? country)
        => country is null
            ? new IpInfoDto(address, null, null, null)
            : new IpInfoDto(address,
                country.TwoLetterCode.ToString(),
                country.ThreeLetterCode.ToString(),
                country.CountryName);
}
