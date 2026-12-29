using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Queries;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using Moq;

namespace ExpressYourself.Application.UnitTests;

public class LookupIpQueryHandlerTests
{
    private readonly Mock<IIpAddressReader> _reader = new();
    private readonly Mock<IIpSource> _source = new();
    private readonly Mock<IIpAdressPersistence> _persistence = new();
    private readonly Mock<ICountryFinder> _countryFinder = new();
    private readonly Mock<ICountryAddStore> _countryAddStore = new();

    private LookupIpQueryHandler Sut() =>
        new(_source.Object, _persistence.Object, _reader.Object,
            _countryFinder.Object, _countryAddStore.Object);

    [Fact]
    public async Task DbHit_ReturnsFromDb_SkipsIp2cAndPersist()
    {
        var stored = new IpRecordDto("8.8.8.8", CountryTwoLetterCode.Create("US"));
        _countryFinder.Setup(c => c.FindByCodeAsync(CountryTwoLetterCode.Create("US"), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(Country.CreateNewCountry("US", "USA", "United States"));
        _reader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync(stored);

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), CancellationToken.None);

        Assert.Equal(new IpInfoDto("8.8.8.8", "US", "USA", "UNITED STATES"), result);
        _source.Verify(s => s.LookupAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _persistence.Verify(p => p.Persist(It.IsAny<Ip>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task NullCode_PersistsIpWithoutCountry()
    {
        _reader.Setup(r => r.FindAsync("192.168.0.1", It.IsAny<CancellationToken>()))
               .ReturnsAsync((IpRecordDto?)null);
        var uknownIP = new IpInfoDto("192.168.0.1", null, null, null);
        _source.Setup(s => s.LookupAsync("192.168.0.1", It.IsAny<CancellationToken>()))
               .ReturnsAsync(uknownIP);

        var result = await Sut().Handle(new LookupIpQuery("192.168.0.1"), CancellationToken.None);

        Assert.Same(uknownIP, result);
        _persistence.Verify(p => p.Persist(
            It.Is<Ip>(i => i.Address == "192.168.0.1" && i.CountryTwoLetterCode == null),
            It.IsAny<CancellationToken>()), Times.Once);
        _countryAddStore.Verify(c => c.AddAsync(It.IsAny<Country>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DbMiss_CountryExists_PersistsIp_DoesNotAddCountry()
    {
        _reader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync((IpRecordDto?)null);
        var resolved = new IpInfoDto("8.8.8.8", "US", "USA", "United States");
        _source.Setup(s => s.LookupAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync(resolved);
        _countryFinder.Setup(c => c.FindByCodeAsync(It.IsAny<CountryTwoLetterCode>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync(Country.CreateNewCountry("US", "USA", "United States"));

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), CancellationToken.None);

        Assert.Equal(resolved with { CountryName = "UNITED STATES" }, result);
        _countryAddStore.Verify(c => c.AddAsync(It.IsAny<Country>(), It.IsAny<CancellationToken>()), Times.Never);
        _persistence.Verify(p => p.Persist(It.IsAny<Ip>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DbMiss_CountryMissing_AddsCountry_ThenPersistsIp()
    {
        _reader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync((IpRecordDto?)null);
        var resolved = new IpInfoDto("8.8.8.8", "US", "USA", "United States");
        _source.Setup(s => s.LookupAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync(resolved);
        _countryFinder.Setup(c => c.FindByCodeAsync(It.IsAny<CountryTwoLetterCode>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Country?)null);

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), CancellationToken.None);

        Assert.Equal(resolved with { CountryName = "UNITED STATES" }, result);
        _countryAddStore.Verify(c => c.AddAsync(It.IsAny<Country>(), It.IsAny<CancellationToken>()), Times.Once);
        _persistence.Verify(p => p.Persist(It.IsAny<Ip>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DbHit_WithoutCountry_ReturnsUnknown_WithoutCountryLookup()
    {
        _reader.Setup(r => r.FindAsync("10.0.0.1", It.IsAny<CancellationToken>()))
               .ReturnsAsync(new IpRecordDto("10.0.0.1", null));

        var result = await Sut().Handle(new LookupIpQuery("10.0.0.1"), CancellationToken.None);

        Assert.Equal(new IpInfoDto("10.0.0.1", null, null, null), result);
        _countryFinder.Verify(c => c.FindByCodeAsync(It.IsAny<CountryTwoLetterCode>(), It.IsAny<CancellationToken>()), Times.Never);
        _source.Verify(s => s.LookupAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
