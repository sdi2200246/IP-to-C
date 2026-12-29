using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Reports;
using Moq;

namespace ExpressYourself.Application.UnitTests;

public class CountryReportQueryHandlerTests
{
    private readonly Mock<ICountryReportReader> _reportReader = new();
    private CountryReportQueryHandler Sut() => new(_reportReader.Object);

    [Fact]
    public async Task NullCodes_PassesNull_ToRepository()
    {
        _reportReader.Setup(r => r.GetAsync(null, It.IsAny<CancellationToken>()))
             .ReturnsAsync(new List<CountryInfoDto>());

        await Sut().Handle(new CountryReportQuery(null), CancellationToken.None);

        _reportReader.Verify(r => r.GetAsync(null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DirtyCodes_AreNormalized_BeforeRepository()
    {
        IReadOnlyCollection<string>? captured = null;
        _reportReader.Setup(r => r.GetAsync(It.IsAny<IReadOnlyCollection<string>?>(), It.IsAny<CancellationToken>()))
             .Callback<IReadOnlyCollection<string>?, CancellationToken>((c, _) => captured = c)
             .ReturnsAsync(new List<CountryInfoDto>());

        await Sut().Handle(new CountryReportQuery(new[] { " gr ", "gr", "USA", "" }), CancellationToken.None);

        Assert.Equal(new[] { "GR" }, captured);   // trim + upper + distinct + μόνο 2-letter
    }
}