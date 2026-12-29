using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Exceptions.CountryExceptions;
using Xunit;

namespace ExpressYourself.Domain.UnitTests.Entities;

public class CountryTests
{
    [Fact]
    public void Create_WithValidInput_SetsAllAttributes()
    {
        // Arrange
        var expectedTwoLetterCode = "GR";
        var expectedThreeLetterCode = "GRC";
        var expectedCountryName = "GREECE";

        // Act
        var country = Country.Create("GR", "GRC", "Greece");

        // Assert
        Assert.Equal(expectedTwoLetterCode, country.TwoLetterCode.Value);
        Assert.Equal(expectedThreeLetterCode, country.ThreeLetterCode.Value);
        Assert.Equal(expectedCountryName, country.CountryName);
    }

    [Fact]
    public void Create_TrimsAndUppercasesCountryName()
    {
        // Arrange
        var expectedCountryName = "GREECE";

        // Act
        var country = Country.Create("GR", "GRC", "  greece  ");

        // Assert
        Assert.Equal(expectedCountryName, country.CountryName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidCountryName_Throws(string? countryName)
    {
        // Arrange
        var act = () => Country.Create("GR", "GRC", countryName!);

        // Act & Assert
        Assert.Throws<InvalidCountryNameException>(act);
    }

    [Fact]
    public void Create_WithInvalidTwoLetterCode_Throws()
    {
        // Arrange
        var act = () => Country.Create("gr", "GRC", "Greece");

        // Act & Assert
        Assert.Throws<InvalidTwoLetterCodeException>(act);
    }

    [Fact]
    public void Create_WithInvalidThreeLetterCode_Throws()
    {
        // Arrange
        var act = () => Country.Create("GR", "grc", "Greece");

        // Act & Assert
        Assert.Throws<InvalidThreeLetterCodeException>(act);
    }
}