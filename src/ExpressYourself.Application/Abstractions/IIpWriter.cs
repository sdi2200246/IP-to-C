using ExpressYourself.Domain.Entities;
namespace ExpressYourself.Application.Abstractions;

public interface IIpWriter
{
    Task AddAsync(Ip ip, CancellationToken ct);
}