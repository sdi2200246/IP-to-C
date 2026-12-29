using ExpressYourself.Application.UseCases;
using ExpressYourself.Application.Services;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Application.UnitTests;

public class IpBatchRefresherHelpersTests
{
    [Fact]
    public void UpdateKnownCodes_NewCountriesList_InsertsNewCodesIntoHashSet()
    {
        // Arrange
        var knownCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "GR", "US" };
        
        var expectedNewCode1 = "FR";
        var expectedNewCode2 = "IT";
        var expectedTotalCount = 4;

        var newCountries = new List<Country>
        {
            Country.Create(expectedNewCode1, "FRA", "France"),
            Country.Create(expectedNewCode2, "ITA", "Italy")
        };

        // Act
        IpBatchRefresher.UpdateKnownCodes(knownCodes, newCountries);

        // Assert
        Assert.Contains(expectedNewCode1, knownCodes);
        Assert.Contains(expectedNewCode2, knownCodes);
        Assert.Equal(expectedTotalCount, knownCodes.Count); 
    }

    [Fact]
    public void ExtractNewCountries_InfosWithExistingAndNewCodes_ReturnsOnlyNewCountries()
    {
        // Arrange
        var knownCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "US" };
        
        var expectedExtractedCode = "GR";
        var expectedResultCount = 1;

        var infosFromApi = new List<IpInfoDto>
        {
            new IpInfoDto("1.1.1.1", "US", "USA", "United States"),
            new IpInfoDto("2.2.2.2", expectedExtractedCode, "GRC", "Greece")
        };

        // Act
        var result = IpBatchRefresher.ExtractNewCountries(infosFromApi, knownCodes);

        // Assert
        Assert.Equal(expectedResultCount, result.Count); 
        Assert.Equal(expectedExtractedCode, result[0].TwoLetterCode.ToString());
    }

    [Fact]
    public void ResolveChangedIps_BatchWithChangedAndUnchangedCodes_ReturnsOnlyIpsWithUpdatedCountries()
    {
        // Arrange
        var expectedAddress = "2.2.2.2";
        var expectedUpdatedCode = "FR";
        var expectedResultCount = 1;

        var ip1 =  Ip.Create("1.1.1.1", CountryTwoLetterCode.Create("US"));
        var ip2 =  Ip.Create(expectedAddress, CountryTwoLetterCode.Create("GR"));
        var dbBatch = new List<Ip> { ip1, ip2 };

        var clientInfos = new Dictionary<string, IpInfoDto>
        {
            // Match the DB, should be ignored.
            { "1.1.1.1", new IpInfoDto("1.1.1.1", "US", null, null) }, 
            
            // Changed from GR to FR, should be updated and returned
            { expectedAddress, new IpInfoDto(expectedAddress, expectedUpdatedCode, null, null) }  
        };

        // Act
        var result = IpBatchRefresher.ResolveChangedIps(dbBatch, clientInfos);

        // Assert
        Assert.Equal(expectedResultCount, result.Count); 
        Assert.Equal(expectedAddress, result[0].Address);
        Assert.Equal(expectedUpdatedCode, result[0].CountryTwoLetterCode.ToString()); 
    }
}