using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Infrastructure.Ip2c.Exceptions;

namespace ExpressYourself.Infrastructure.Ip2c;

public sealed class Ip2cLookup(HttpClient http) : IIpSource
{
    public async Task<IpInfoDto> LookupAsync(string address, CancellationToken ct = default)
    {
        using var response = await http.GetAsync(address, ct);   // BaseAddress = https://ip2c.org/
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync(ct);

        var r = Ip2cResponseParser.Parse(body);
        return r.Status switch
        {
            Ip2cStatus.Found => new IpInfoDto(address, r.Code2, r.Code3, r.Name),
            Ip2cStatus.Unknown => new IpInfoDto(address, null, null, null),
            _ => throw new Ip2cContractException(address, body),
        };
    }
}