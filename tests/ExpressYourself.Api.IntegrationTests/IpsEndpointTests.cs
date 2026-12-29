using ExpressYourself.Application.Dtos;
using System.Net;
using System.Net.Http.Json;
using Xunit;
// HTTP PATH

namespace ExpressYourself.Api.IntegrationTests;

public class IpsEndpointTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public IpsEndpointTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_KnownIp_Returns200WithCountry()
    {
        var res = await _client.GetAsync("/api/ips/8.8.8.8");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var dto = await res.Content.ReadFromJsonAsync<IpInfoDto>();
        Assert.Equal("US", dto!.TwoLetterCode);
        Assert.Equal("USA", dto.ThreeLetterCode);
    }

    [Fact]
    public async Task Get_EveryRequest_GetsItsOwnCorrelationId()
    {
        var first = await _client.GetAsync("/api/ips/8.8.8.8");
        var second = await _client.GetAsync("/api/ips/8.8.8.8");

        var firstId = Guid.Parse(first.Headers.GetValues("X-Correlation-ID").Single());
        var secondId = Guid.Parse(second.Headers.GetValues("X-Correlation-ID").Single());
        Assert.NotEqual(firstId, secondId);
    }

    [Fact]
    public async Task Get_UnknownIp_Returns404()
    {
        var res = await _client.GetAsync("/api/ips/10.0.0.1");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task Get_ContractBreach_Returns502()
    {
        var res = await _client.GetAsync("/api/ips/1.2.3.4");
        Assert.Equal(HttpStatusCode.BadGateway, res.StatusCode);
    }

    [Fact]
    public async Task Get_SameIpTwice_CallsIp2cOnce()
    {
        var start = _factory.Ip2c.Calls;

        await _client.GetAsync("/api/ips/203.0.113.7");
        await _client.GetAsync("/api/ips/203.0.113.7");

        Assert.Equal(start + 1, _factory.Ip2c.Calls);   // 2nd served from cache
    }
}