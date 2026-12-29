using System.Net;
using System.Net.Http.Json;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Api.IntegrationTests;

public class ReportsEndpointTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    private static readonly DateTime GreeceOld = new(2026, 01, 01, 10, 00, 00, DateTimeKind.Utc);
    private static readonly DateTime GreeceNew = new(2026, 01, 02, 12, 30, 00, DateTimeKind.Utc);

    public ReportsEndpointTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task SeedAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ExpressYourselfDbContext>();
        if (await db.Countries.AnyAsync()) return;

        db.Countries.Add(Country.Create("GR", "GRC", "Greece"));
        db.Countries.Add(Country.Create("IT", "ITA", "Italy"));
        await db.SaveChangesAsync();

        AddIp(db, "1.1.1.1", "GR", GreeceOld);
        AddIp(db, "1.1.1.2", "GR", GreeceNew);
        AddIp(db, "2.2.2.1", "IT", GreeceNew);
        await db.SaveChangesAsync();

        static void AddIp(ExpressYourselfDbContext db, string address, string code, DateTime when)
        {
            var ip = Ip.Create(address, CountryTwoLetterCode.Create(code));
            db.IpAddresses.Add(ip);
            db.Entry(ip).Property(x => x.LastUpdatedAt).CurrentValue = when;
        }
    }

    private async Task<List<CountryInfoDto>> GetAsync(string query = "")
    {
        var res = await _client.GetAsync($"/api/reports/countries{query}");
        var body = await res.Content.ReadAsStringAsync();
        Assert.True(res.StatusCode == HttpStatusCode.OK, body);
        return (await res.Content.ReadFromJsonAsync<List<CountryInfoDto>>())!;
    }

    [Fact]
    public async Task NoFilter_ReturnsAllCountries_WithCountsAndLatestUpdate()
    {
        await SeedAsync();
        var report = await GetAsync();

        Assert.Equal(2, report.Count);
        var greece = Assert.Single(report, r => r.CountryName == "GREECE");   // domain uppercases
        Assert.Equal(2, greece.AddressesCount);
        Assert.Equal(GreeceNew, greece.LastAddressUpdated);                    // το Max()
    }

    [Fact]
    public async Task Filter_ReturnsOnlyRequestedCountry()
    {
        await SeedAsync();
        var report = await GetAsync("?codes=IT");

        Assert.Single(report);
        Assert.Equal("ITALY", report[0].CountryName);
    }

    [Fact]
    public async Task Filter_OnlyInvalidCodes_ReturnsEmpty_NotEverything()
    {
        await SeedAsync();
        var report = await GetAsync("?codes=USA&codes=1");
        Assert.Empty(report);
    }
}