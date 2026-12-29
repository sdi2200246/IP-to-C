using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Application.Abstractions;

public interface IIpReader
{
    Task<IpRecordDto?> FindAsync(string address, CancellationToken ct);
}