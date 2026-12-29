using ExpressYourself.Application.Dtos;
namespace ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;

public interface IIpBatchWriter
{
    Task UpdateRangeAsync(IReadOnlyList<Ip> batch,CancellationToken ct);
}
