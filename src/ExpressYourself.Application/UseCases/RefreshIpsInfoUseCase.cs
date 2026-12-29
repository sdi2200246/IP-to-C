using Microsoft.Extensions.Logging;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.UseCases;

public class RefreshIpsInfoUseCase : IRefreshIpsInfoUseCase
{
    private readonly IIpPageReader _ipPageReader;
    private readonly  IIpBatchRefresher _ipBatchRefresher;
    private readonly ILogger<RefreshIpsInfoUseCase> _logger;
    private const int PageSize = 100;

    public RefreshIpsInfoUseCase(
        IIpBatchRefresher ipBatchRefresher,
        IIpPageReader ipPageReader,
        ILogger<RefreshIpsInfoUseCase> logger)
    {
        _ipPageReader = ipPageReader;
        _ipBatchRefresher = ipBatchRefresher;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken ct)
    {
        _logger.LogInformation("RefreshIpsInfoJob started");

        int updatedCount = 0,
        page = 0;
        IReadOnlyList<Ip> batch;

        while ((batch = await _ipPageReader.GetPageAsync(page++, PageSize, ct)).Count > 0)
        {
            updatedCount += await _ipBatchRefresher.RefreshAsync(batch , ct);
        }
        _logger.LogInformation("RefreshIpsInfoJob: {Count} Ips updated", updatedCount);
    }
}