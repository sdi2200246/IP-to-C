using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.UseCases;
using Microsoft.Extensions.Logging;
using Moq;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Application.UnitTests;

public class RefreshIpsInfoUseCaseTests
{
    private const int ExpectedPageSize = 100;

    private readonly Mock<IIpPageReader> _ipPageReader = new();
    private readonly Mock<IIpBatchRefresher> _batchRefresher = new();
    private readonly Mock<ILogger<RefreshIpsInfoUseCase>> _logger = new();
    private readonly RefreshIpsInfoUseCase _useCase;

    public RefreshIpsInfoUseCaseTests()
    {
        _useCase = new RefreshIpsInfoUseCase(
            _batchRefresher.Object,
            _ipPageReader.Object,
            _logger.Object);
    }

    private static Ip AnIp(string address) =>
        Ip.Create(address, CountryTwoLetterCode.Create("GR"));

    /// <summary>Returns the given pages in order, then an empty page to stop the loop.</summary>
    private void SetupPages(params IReadOnlyList<Ip>[] pages)
    {
        var seq = _ipPageReader.SetupSequence(x =>
            x.GetPageAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()));

        foreach (var page in pages)
            seq = seq.ReturnsAsync(page);

        seq.ReturnsAsync(Array.Empty<Ip>());
    }

    [Fact]
    public async Task ExecuteAsync__FirstPageEmpty__NeverCallsRefresher()
    {
        SetupPages();

        await _useCase.ExecuteAsync(CancellationToken.None);

        _batchRefresher.Verify(x => x.RefreshAsync(
            It.IsAny<IReadOnlyList<Ip>>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task ExecuteAsync__SinglePage__PassesThatBatchToRefresher()
    {
        var batch = new List<Ip> { AnIp("1.2.3.4") };
        SetupPages(batch);

        await _useCase.ExecuteAsync(CancellationToken.None);

        _batchRefresher.Verify(x => x.RefreshAsync(batch, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task ExecuteAsync__MultiplePages__RequestsIncrementingPagesUntilEmpty()
    {
        SetupPages(
            new List<Ip> { AnIp("1.1.1.1") },
            new List<Ip> { AnIp("2.2.2.2") });

        await _useCase.ExecuteAsync(CancellationToken.None);

        _ipPageReader.Verify(x => x.GetPageAsync(0, ExpectedPageSize, It.IsAny<CancellationToken>()), Times.Once());
        _ipPageReader.Verify(x => x.GetPageAsync(1, ExpectedPageSize, It.IsAny<CancellationToken>()), Times.Once());
        _ipPageReader.Verify(x => x.GetPageAsync(2, ExpectedPageSize, It.IsAny<CancellationToken>()), Times.Once());
        _ipPageReader.Verify(x => x.GetPageAsync(3, It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task ExecuteAsync__WhenCalled__ForwardsCancellationTokenToCollaborators()
    {
        using var cts = new CancellationTokenSource();
        var batch = new List<Ip> { AnIp("1.2.3.4") };
        SetupPages(batch);

        await _useCase.ExecuteAsync(cts.Token);

        _ipPageReader.Verify(x => x.GetPageAsync(It.IsAny<int>(), It.IsAny<int>(), cts.Token), Times.AtLeastOnce());
        _batchRefresher.Verify(x => x.RefreshAsync(batch, cts.Token), Times.Once());
    }
}