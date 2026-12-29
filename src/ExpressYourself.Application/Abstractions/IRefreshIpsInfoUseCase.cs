namespace ExpressYourself.Application.Abstractions;

public interface IRefreshIpsInfoUseCase
{
    Task ExecuteAsync(CancellationToken ct);
}