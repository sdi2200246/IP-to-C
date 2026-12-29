using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Queries;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ExpressYourself.Application.UnitTests;

public class LookupIpQueryHandlerTests
{
    private readonly Mock<IIpReader> _ipReader = new();
    private readonly Mock<IIpSource> _ipSource = new();
    private readonly Mock<IIpWriter> _ipWriter = new();
    private readonly Mock<ICountryReader> _countryReader = new();
    private readonly Mock<ICountryWriter> _countryWriter = new();

    private LookupIpQueryHandler Sut() =>
        new(_ipSource.Object, _ipWriter.Object, _ipReader.Object,
            _countryReader.Object, _countryWriter.Object,
            NullLogger<LookupIpQueryHandler>.Instance);

    [Fact]
    public async Task DbHit_ReturnsFromDb_SkipsIp2cAndPersist()
    {
        var stored = new IpRecordDto("8.8.8.8", CountryTwoLetterCode.Create("US"));
        _countryReader.Setup(c => c.FindByCodeAsync(CountryTwoLetterCode.Create("US"), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(Country.Create("US", "USA", "United States"));
        _ipReader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync(stored);

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), CancellationToken.None);

        Assert.Equal(new IpInfoDto("8.8.8.8", "US", "USA", "UNITED STATES"), result);
        _ipSource.Verify(s => s.LookupAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _ipWriter.Verify(p => p.AddAsync(It.IsAny<Ip>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task NullCode_PersistsIpWithoutCountry()
    {
        _ipReader.Setup(r => r.FindAsync("192.168.0.1", It.IsAny<CancellationToken>()))
               .ReturnsAsync((IpRecordDto?)null);
        var uknownIP = new IpInfoDto("192.168.0.1", null, null, null);
        _ipSource.Setup(s => s.LookupAsync("192.168.0.1", It.IsAny<CancellationToken>()))
               .ReturnsAsync(uknownIP);

        var result = await Sut().Handle(new LookupIpQuery("192.168.0.1"), CancellationToken.None);

        Assert.Same(uknownIP, result);
        _ipWriter.Verify(p => p.AddAsync(
            It.Is<Ip>(i => i.Address == "192.168.0.1" && i.CountryTwoLetterCode == null),
            It.IsAny<CancellationToken>()), Times.Once);
        _countryWriter.Verify(c => c.AddAsync(It.IsAny<Country>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DbMiss_CountryExists_PersistsIp_DoesNotAddCountry()
    {
        _ipReader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync((IpRecordDto?)null);
        var resolved = new IpInfoDto("8.8.8.8", "US", "USA", "United States");
        _ipSource.Setup(s => s.LookupAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync(resolved);
        _countryReader.Setup(c => c.FindByCodeAsync(It.IsAny<CountryTwoLetterCode>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(Country.Create("US", "USA", "United States"));

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), CancellationToken.None);

        Assert.Equal(resolved with { CountryName = "UNITED STATES" }, result);
        _countryWriter.Verify(c => c.AddAsync(It.IsAny<Country>(), It.IsAny<CancellationToken>()), Times.Never);
        _ipWriter.Verify(p => p.AddAsync(It.IsAny<Ip>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DbMiss_CountryMissing_AddsCountry_ThenPersistsIp()
    {
        _ipReader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync((IpRecordDto?)null);
        var resolved = new IpInfoDto("8.8.8.8", "US", "USA", "United States");
        _ipSource.Setup(s => s.LookupAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync(resolved);
        _countryReader.Setup(c => c.FindByCodeAsync(It.IsAny<CountryTwoLetterCode>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Country?)null);

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), CancellationToken.None);

        Assert.Equal(resolved with { CountryName = "UNITED STATES" }, result);
        _countryWriter.Verify(c => c.AddAsync(It.IsAny<Country>(), It.IsAny<CancellationToken>()), Times.Once);
        _ipWriter.Verify(p => p.AddAsync(It.IsAny<Ip>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DbHit_WithoutCountry_ReturnsUnknown_WithoutCountryLookup()
    {
        _ipReader.Setup(r => r.FindAsync("10.0.0.1", It.IsAny<CancellationToken>()))
               .ReturnsAsync(new IpRecordDto("10.0.0.1", null));

        var result = await Sut().Handle(new LookupIpQuery("10.0.0.1"), CancellationToken.None);

        Assert.Equal(new IpInfoDto("10.0.0.1", null, null, null), result);
        _countryReader.Verify(c => c.FindByCodeAsync(It.IsAny<CountryTwoLetterCode>(), It.IsAny<CancellationToken>()), Times.Never);
        _ipSource.Verify(s => s.LookupAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
