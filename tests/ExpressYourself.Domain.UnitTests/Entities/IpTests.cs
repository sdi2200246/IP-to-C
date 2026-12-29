// tests/ExpressYourself.Domain.UnitTests/Entities/IpTests.cs
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Exceptions.IpExceptions;
using ExpressYourself.Domain.Values;
using Xunit;

namespace ExpressYourself.Domain.UnitTests.Entities;

public class IpTests
{
    [Fact]
    public void Create_WithValidAddressAndCountry_SetsAllAttributes()
    {
        // Arrange
        var expectedAddress = "192.168.1.1";
        var expectedCountryCode = CountryTwoLetterCode.Create("GR");

        // Act
        var ip = Ip.Create("192.168.1.1", expectedCountryCode);

        // Assert
        Assert.Equal(expectedAddress, ip.Address);
        Assert.Equal(expectedCountryCode, ip.CountryTwoLetterCode);
    }

    [Fact]
    public void Create_WithNullCountry_SetsCountryToNull()
    {
        // Arrange
        var expectedAddress = "10.0.0.1";

        // Act
        var ip = Ip.Create("10.0.0.1", null);

        // Assert
        Assert.Equal(expectedAddress, ip.Address);
        Assert.Null(ip.CountryTwoLetterCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("256.1.1.1")]          // octet out of range
    [InlineData("192.168.1")]          // too few octets
    [InlineData("192.168.1.1.1")]      // too many octets
    [InlineData("192.168.01.1")]       // leading zero — round-trip check rejects
    [InlineData("::1")]                // IPv6
    [InlineData("not-an-ip")]
    public void Create_WithInvalidAddress_Throws(string? address)
    {
        // Arrange
        void CreateIp() => Ip.Create(address!, null);

        // Act & Assert
        Assert.Throws<InvalidIpAddressException>(CreateIp);
    }
}