using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Application.Abstractions
{
    public interface IIpLookup
    {
        Task<IpInfoDto> LookupAsync(string address, CancellationToken ct = default);
    }
}
