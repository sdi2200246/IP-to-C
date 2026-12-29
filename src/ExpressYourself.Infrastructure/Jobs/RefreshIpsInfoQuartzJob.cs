using Microsoft.Extensions.Logging;
using Quartz;
using ExpressYourself.Application.Abstractions;

namespace ExpressYourself.Infrastructure.Jobs;

[DisallowConcurrentExecution]
public class RefreshIpsInfoQuartzJob : IJob
{
    private readonly IRefreshIpsInfoUseCase _useCase;
    private readonly ILogger<RefreshIpsInfoQuartzJob> _logger;

    public RefreshIpsInfoQuartzJob(
        IRefreshIpsInfoUseCase useCase, 
        ILogger<RefreshIpsInfoQuartzJob> logger)
    {
        _useCase = useCase;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        // The job has no HTTP request, so it opens its own scope: one id per run.
        using var scope = _logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = Guid.NewGuid() });
        _logger.LogWarning("Job {JobKey} started", context.JobDetail.Key.ToString());

        try
        {
            await _useCase.ExecuteAsync(context.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Job {JobKey} failed during execution.", context.JobDetail.Key);
            var jobException = new JobExecutionException(ex)
            {
                RefireImmediately = false 
            };
            throw jobException;
        }
    }
}