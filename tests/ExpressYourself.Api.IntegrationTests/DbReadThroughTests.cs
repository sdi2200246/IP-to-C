using System.Net;
using System.Net.Http.Json;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Api.IntegrationTests;

public class DbReadThroughTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public DbReadThroughTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UnknownIp_AfterCacheEvicted_IsServedFromDb_NotIp2c()
    {
        const string ip = "10.0.0.1";
        var start = _factory.Ip2c.Calls;

        var first = await _client.GetAsync($"/api/ips/{ip}");
        _factory.Services.GetRequiredService<IIpCache>().Evict(ip);
        var second = await _client.GetAsync($"/api/ips/{ip}");

        Assert.Equal(HttpStatusCode.NotFound, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Equal(start + 1, _factory.Ip2c.Calls);
    }

    [Fact]
    public async Task SecondCall_AfterCacheEvicted_IsServedFromDb_NotIp2c()
    {
        const string ip = "8.8.8.8";
        var start = _factory.Ip2c.Calls;

        // 1η: cache miss + DB miss → ip2c → persist στη βάση
        var first = await _client.GetAsync($"/api/ips/{ip}");
        var firstBody = await first.Content.ReadAsStringAsync();
        Assert.True(first.StatusCode == HttpStatusCode.OK, firstBody);
        Assert.Equal(start + 1, _factory.Ip2c.Calls);

        // σβήνουμε ΜΟΝΟ το cache → η 2η κλήση δεν μπορεί να έρθει από cache
        _factory.Services.GetRequiredService<IIpCache>().Evict(ip);

        // 2η: cache miss → DB HIT (το ip2c ΔΕΝ ξανακαλείται)
        var second = await _client.GetAsync($"/api/ips/{ip}");
        var secondBody = await second.Content.ReadAsStringAsync();
        Assert.True(second.StatusCode == HttpStatusCode.OK, secondBody);   // ← το exception μπαίνει εδώ
        Assert.Equal(start + 1, _factory.Ip2c.Calls);   // απόδειξη: ήρθε από τη ΒΑΣΗ

        var dto = await second.Content.ReadFromJsonAsync<IpInfoDto>();
        Assert.Equal("US", dto!.TwoLetterCode);
        Assert.Equal("USA", dto.ThreeLetterCode);
    }
}