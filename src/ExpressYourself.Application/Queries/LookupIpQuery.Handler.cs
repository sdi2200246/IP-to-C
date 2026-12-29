using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using MediatR;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;


namespace ExpressYourself.Application.Queries;

public sealed class LookupIpQueryHandler : IRequestHandler<LookupIpQuery, IpInfoDto>
{
    private readonly IIpSource _ip2cClient;
    private readonly IIpAddressReader _ipReader;
    private readonly IIpAdressPersistence _persistence;
    private readonly ICountryFinder _countryFinder;
    private readonly ICountryAddStore _countryAddStore;

    public LookupIpQueryHandler(
        IIpSource ip2cClient,
        IIpAdressPersistence persistence,
        IIpAddressReader ipReader,
        ICountryFinder countryFinder,
        ICountryAddStore countryAddStore)
    {
        _ip2cClient = ip2cClient;
        _persistence = persistence;
        _ipReader = ipReader;
        _countryFinder = countryFinder;
        _countryAddStore = countryAddStore;
    }

    public async Task<IpInfoDto> Handle(LookupIpQuery query, CancellationToken ct)
    {
        var ip_querry = query.Address;

        var stored_ip = await _ipReader.FindAsync(ip_querry, ct);
        if (stored_ip is not null)
        {
            var stored_country = stored_ip.CountryCode is { } code
                ? await _countryFinder.FindByCodeAsync(code, ct)
                : null;
            return ToDto(ip_querry, stored_country);
        }

        var resolved_ip = await _ip2cClient.LookupAsync(ip_querry, ct);

        if (resolved_ip.TwoLetterCode is null)
        {
            // Saved without a country; the refresh job fills it in once ip2c knows it.
            await _persistence.Persist(Ip.CreateNewIp(ip_querry, null), ct);
            return resolved_ip;
        }

        var country_id = CountryTwoLetterCode.Create(resolved_ip.TwoLetterCode);
        var country = await _countryFinder.FindByCodeAsync(country_id, ct);

        if (country is null)
        {
            country = Country.CreateNewCountry(resolved_ip.TwoLetterCode, resolved_ip.ThreeLetterCode!, resolved_ip.CountryName!);
            await _countryAddStore.AddAsync(country, ct);
        }

        var new_ip = Ip.CreateNewIp(resolved_ip.Address, country_id);
        await _persistence.Persist(new_ip, ct);
        return ToDto(ip_querry, country);
    }

    private static IpInfoDto ToDto(string address, Country? country)
        => country is null
            ? new IpInfoDto(address, null, null, null)
            : new IpInfoDto(address,
                country.TwoLetterCode.ToString(),
                country.ThreeLetterCode.ToString(),
                country.CountryName);
}
