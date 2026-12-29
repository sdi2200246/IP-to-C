using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Persistence.Commands;
using ExpressYourself.Infrastructure.Persistence.Queries;
using Moq;

namespace ExpressYourself.Infrastructure.UnitTests.Caching;

public class CachedIpDecoratorTests
{
    private static readonly IpRecordDto Record = new("8.8.8.8", CountryTwoLetterCode.Create("US"));

    private readonly Mock<IIpCache> _cache = new();
    private readonly Mock<IIpReader> _ipReader = new();
    private readonly Mock<IIpWriter> _ipWriter = new();

    private Task<IpRecordDto?> Find() =>
        new CachedIpReader(_ipReader.Object, _cache.Object).FindAsync("8.8.8.8", CancellationToken.None);

    [Fact]
    public async Task Read_CacheHit_SkipsDb()
    {
        _cache.Setup(c => c.Get("8.8.8.8")).Returns(Record);

        Assert.Same(Record, await Find());
        _ipReader.Verify(r => r.FindAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Read_CacheMiss_DbHit_CachesRecord()
    {
        _ipReader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>())).ReturnsAsync(Record);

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
        var ip = Ip.Create("8.8.8.8", CountryTwoLetterCode.Create("US"));

        await new CachedIpWriter(_ipWriter.Object, _cache.Object).AddAsync(ip, CancellationToken.None);

        _ipWriter.Verify(p => p.AddAsync(ip, It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(c => c.Set(Record), Times.Once);
    }
}
