
using ExpressYourself.Api.IntegrationTests;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Infrastructure.Persistence.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Infrastructure.UnitTests.Persistence.Queries
{
    public class IpPageReaderTests : IClassFixture<ApiFactory>
    {

        [Fact(DisplayName = "IpPageReader Test InMemory Tets")]
        public async Task FetchPageAsync_Collect_AllIpsFromDbAndPageSizeTest()
        {
            ApiFactory _factory = new();
            // Arrange
            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();


            var ips = new[]
            {
            Ip.Create("123.12.34.112", CountryTwoLetterCode.Create("CN")),
            Ip.Create("123.12.34.120", CountryTwoLetterCode.Create("CN")),
            Ip.Create("123.23.45.100", CountryTwoLetterCode.Create("VN")),
            Ip.Create("203.23.45.100", CountryTwoLetterCode.Create("AU")),
            Ip.Create("203.23.45.101", CountryTwoLetterCode.Create("AU")),
            Ip.Create("203.23.45.102", CountryTwoLetterCode.Create("AU")),
            Ip.Create("203.23.45.103", CountryTwoLetterCode.Create("AU")),
            Ip.Create("203.23.46.103", CountryTwoLetterCode.Create("AU")),
            Ip.Create("203.24.46.103", CountryTwoLetterCode.Create("AU")),
            Ip.Create("204.24.46.101", CountryTwoLetterCode.Create("US")),
            Ip.Create("204.24.46.102", CountryTwoLetterCode.Create("US")),
            Ip.Create("204.24.46.103", CountryTwoLetterCode.Create("US"))
        };


            db.IpAddresses.AddRange(ips);

            await db.SaveChangesAsync();


            var sut = new IpPageReader(db);


            // Act
            var firstPage = await sut.GetPageAsync(
                page: 0,
                pageSize: 10);

            var secondPage = await sut.GetPageAsync(
                page: 1,
                pageSize: 10);


            // Assert
            Assert.Equal(10, firstPage.Count);

            Assert.Equal("123.12.34.112", firstPage[0].Address);
            Assert.Equal("204.24.46.101", firstPage[9].Address);


            Assert.Equal(2, secondPage.Count);

            Assert.Equal("204.24.46.102", secondPage[0].Address);
            Assert.Equal("204.24.46.103", secondPage[1].Address);

        }
        [Fact (DisplayName = "Assert Empty result after limit page")]
        public async Task FetchPageAsync_WhenPageDoesNotExist_ReturnsEmptyList()
        {
            ApiFactory _factory = new();
            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ExpressYourselfDbContext>();


            var ips = new[]
            {
        Ip.Create("32.32.32.32", CountryTwoLetterCode.Create("CN")),
        Ip.Create("31.31.31.31", CountryTwoLetterCode.Create("CN")),
        Ip.Create("22.22.22.22", CountryTwoLetterCode.Create("VN")),
        Ip.Create("21.21.21.21", CountryTwoLetterCode.Create("AU")),
        Ip.Create("20.20.20.20", CountryTwoLetterCode.Create("AU")),
        Ip.Create("19.19.19.19", CountryTwoLetterCode.Create("AU")),
        Ip.Create("80.23.80.80", CountryTwoLetterCode.Create("AU")),
        Ip.Create("89.89.89.89", CountryTwoLetterCode.Create("AU")),
        Ip.Create("100.100.100.100", CountryTwoLetterCode.Create("AU")),
        Ip.Create("204.204.204.204", CountryTwoLetterCode.Create("US")),
        Ip.Create("172.0.46.102", CountryTwoLetterCode.Create("US")),
        Ip.Create("123.123.123.123", CountryTwoLetterCode.Create("US"))
    };

            db.IpAddresses.AddRange(ips);

            await db.SaveChangesAsync();


            var sut = new IpPageReader(db);


            var result = await sut.GetPageAsync(
                page: 2,
                pageSize: 10);


            Assert.Empty(result);
        
     }
   }
}
