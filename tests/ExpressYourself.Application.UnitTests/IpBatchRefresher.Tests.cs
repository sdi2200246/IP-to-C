using Moq;
using Xunit;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Services;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Application.Tests.Services;

public class IpBatchRefresherOrchestrationTests
{
    private readonly Mock<IIpSource> _mockGateway = new();
    private readonly Mock<ICountryReadStore> _mockCountryReader = new();
    private readonly Mock<ICountryBatchWriteStore> _mockCountryWriter = new();
    private readonly Mock<IIpBatchUpdate> _mockUpdater = new();

    private readonly IpBatchRefresher _refresher;

    public IpBatchRefresherOrchestrationTests()
    {
        _refresher = new IpBatchRefresher(
            _mockGateway.Object,
            _mockCountryReader.Object,
            _mockCountryWriter.Object,
            _mockUpdater.Object);
    }

    private void GivenDbCountries(params string[] codes) =>
        _mockCountryReader.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(codes.Select(c => Country.CreateNewCountry(c, c + "X", c + " Land")).ToList());

    private void GivenGatewayReturns(string address, string? twoLetterCode) =>
        _mockGateway.Setup(x => x.LookupAsync(address, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new IpInfoDto(address, twoLetterCode,
                twoLetterCode is null ? null : twoLetterCode + "X",
                twoLetterCode is null ? null : twoLetterCode + " Land"));

    private static Ip AnIp(string address, string countryCode) =>
        Ip.CreateNewIp(address, CountryTwoLetterCode.Create(countryCode));

    private void VerifyCountriesWritten(Times times) =>
        _mockCountryWriter.Verify(x => x.CreateBatchAsync(
            It.IsAny<IReadOnlyList<Country>>(), It.IsAny<CancellationToken>()), times);

    private void VerifyIpsUpdated(Times times) =>
        _mockUpdater.Verify(x => x.UpdateBatch(
            It.IsAny<IReadOnlyList<Ip>>(), It.IsAny<CancellationToken>()), times);


    [Fact]
    public async Task ProcessBatchAsync__NewCountryAndChangedIp__WritesCountriesAndUpdatesIps()
    {
        var expectedAddress = "1.2.3.4";
        GivenDbCountries("US");
        GivenGatewayReturns(expectedAddress, "FR");

        var updated = await _refresher.ProcessBatchAsync(
            new List<Ip> { AnIp(expectedAddress, "GR") }, CancellationToken.None);

        Assert.Equal(1, updated);
        VerifyCountriesWritten(Times.Once());
        VerifyIpsUpdated(Times.Once());
    }

    [Fact]
    public async Task ProcessBatchAsync__KnownCountryButChangedIp__UpdatesIpsWithoutWritingCountries()
    {
        var expectedAddress = "1.2.3.4";
        GivenDbCountries("US", "GR");
        GivenGatewayReturns(expectedAddress, "US");

        var updated = await _refresher.ProcessBatchAsync(
            new List<Ip> { AnIp(expectedAddress, "GR") }, CancellationToken.None);

        Assert.Equal(1, updated);
        VerifyCountriesWritten(Times.Never());
        VerifyIpsUpdated(Times.Once());
    }

    [Fact]
    public async Task ProcessBatchAsync__KnownCountryAndIpUnchanged__WritesNothing()
    {
        var expectedAddress = "1.2.3.4";
        GivenDbCountries("US");
        GivenGatewayReturns(expectedAddress, "US");

        var updated = await _refresher.ProcessBatchAsync(
            new List<Ip> { AnIp(expectedAddress, "US") }, CancellationToken.None);

        Assert.Equal(0, updated);
        VerifyCountriesWritten(Times.Never());
        VerifyIpsUpdated(Times.Never());
    }

    [Fact]
    public async Task ProcessBatchAsync__StoredWithoutCountryNowKnown__UpdatesIp()
    {
        var expectedAddress = "1.2.3.4";
        GivenDbCountries("US");
        GivenGatewayReturns(expectedAddress, "US");
        var ip = Ip.CreateNewIp(expectedAddress, null);

        var updated = await _refresher.ProcessBatchAsync(new List<Ip> { ip }, CancellationToken.None);

        Assert.Equal(1, updated);
        Assert.Equal("US", ip.CountryTwoLetterCode?.ToString());
        VerifyIpsUpdated(Times.Once());
    }

    [Fact]
    public async Task ProcessBatchAsync__GatewayReturnsNullCode__SkipsIpEntirely()
    {
        var expectedAddress = "1.2.3.4";
        GivenDbCountries("US");
        GivenGatewayReturns(expectedAddress, null);

        var updated = await _refresher.ProcessBatchAsync(
            new List<Ip> { AnIp(expectedAddress, "GR") }, CancellationToken.None);

        Assert.Equal(0, updated);
        VerifyCountriesWritten(Times.Never());
        VerifyIpsUpdated(Times.Never());
    }

    [Fact]
    public async Task ProcessBatchAsync__EmptyBatch__CallsNoGatewayAndNoWrites()
    {
        GivenDbCountries("US");

        var updated = await _refresher.ProcessBatchAsync(Array.Empty<Ip>(), CancellationToken.None);

        Assert.Equal(0, updated);
        _mockGateway.Verify(x => x.LookupAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never());
        VerifyCountriesWritten(Times.Never());
        VerifyIpsUpdated(Times.Never());
    }

    [Fact]
    public async Task ProcessBatchAsync__CalledTwice__ReadsCountriesFromStoreOnlyOnce()
    {
        GivenDbCountries("US");
        GivenGatewayReturns("1.1.1.1", "US");
        GivenGatewayReturns("2.2.2.2", "US");

        await _refresher.ProcessBatchAsync(new List<Ip> { AnIp("1.1.1.1", "US") }, CancellationToken.None);
        await _refresher.ProcessBatchAsync(new List<Ip> { AnIp("2.2.2.2", "US") }, CancellationToken.None);

        _mockCountryReader.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task ProcessBatchAsync__CountrySeenInEarlierBatch__IsNotWrittenAgain()
    {
        GivenDbCountries("US");
        GivenGatewayReturns("1.1.1.1", "FR");
        GivenGatewayReturns("2.2.2.2", "FR");

        await _refresher.ProcessBatchAsync(new List<Ip> { AnIp("1.1.1.1", "GR") }, CancellationToken.None);
        await _refresher.ProcessBatchAsync(new List<Ip> { AnIp("2.2.2.2", "GR") }, CancellationToken.None);

        VerifyCountriesWritten(Times.Once());
        VerifyIpsUpdated(Times.Exactly(2));
    }

    [Fact]
    public async Task ProcessBatchAsync__TwoIpsOneChanged__UpdatesOnlyTheChangedIp()
    {
        GivenDbCountries("US", "GR");
        GivenGatewayReturns("1.1.1.1", "US");   // unchanged
        GivenGatewayReturns("2.2.2.2", "US");   // GR -> US

        var updated = await _refresher.ProcessBatchAsync(
            new List<Ip> { AnIp("1.1.1.1", "US"), AnIp("2.2.2.2", "GR") }, CancellationToken.None);

        Assert.Equal(1, updated);
        _mockUpdater.Verify(x => x.UpdateBatch(
            It.Is<IReadOnlyList<Ip>>(l => l.Single().Address == "2.2.2.2"),
            It.IsAny<CancellationToken>()), Times.Once());
    }
}