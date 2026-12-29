using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.Abstractions
{
    public interface IIpPageReader
    {
        Task<IReadOnlyList<Ip>> GetPageAsync(
        int page,
        int pageSize,  //For pagination
        CancellationToken ct = default);
    }
}
