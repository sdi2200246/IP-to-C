using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Persistence.Commands;
using ExpressYourself.Infrastructure.Persistence.Queries;
using Moq;

namespace ExpressYourself.Infrastructure.UnitTests.Caching;

public class CachedIpDecoratorsTests
{
    private static readonly IpRecordDto Record = new("8.8.8.8", CountryTwoLetterCode.Create("US"));

    private readonly Mock<IIpCache> _cache = new();
    private readonly Mock<IIpAddressReader> _reader = new();
    private readonly Mock<IIpAdressPersistence> _persistence = new();

    private Task<IpRecordDto?> Find() =>
        new CachedIpAddressReader(_reader.Object, _cache.Object).FindAsync("8.8.8.8", CancellationToken.None);

    [Fact]
    public async Task Read_CacheHit_SkipsDb()
    {
        _cache.Setup(c => c.Get("8.8.8.8")).Returns(Record);

        Assert.Same(Record, await Find());
        _reader.Verify(r => r.FindAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Read_CacheMiss_DbHit_CachesRecord()
    {
        _reader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>())).ReturnsAsync(Record);

        Assert.Same(Record, await Find());
        _cache.Verify(c => c.Set(Record), Times.Once);
    }

    [Fact]
    public async Task Read_CacheMiss_DbMiss_CachesNothing()
    {
        Assert.Null(await Find());
        _cache.Verify(c => c.Set(It.IsAny<IpRecordDto>()), Times.Never);
    }

    [Fact]
    public async Task Persist_WritesDb_ThenCaches()
    {
        var ip = Ip.CreateNewIp("8.8.8.8", CountryTwoLetterCode.Create("US"));

        await new CachedIpPersistence(_persistence.Object, _cache.Object).Persist(ip, CancellationToken.None);

        _persistence.Verify(p => p.Persist(ip, It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(c => c.Set(Record), Times.Once);
    }
}
