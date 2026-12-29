using ExpressYourself.Domain.Exceptions.CountryExceptions;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Domain.Entities;
public class Country
{
    public CountryTwoLetterCode TwoLetterCode { get; } // primary key
    public CountryThreeLetterCode ThreeLetterCode { get; }
    public string CountryName { get; } = null!;

    private Country(){ } //ef core DONT DELETE IT AND DONT CHANGE IT ! 

    private Country(CountryTwoLetterCode twoLetterCode,  CountryThreeLetterCode threeLetterCode, string countryName) // constructor
    {
        TwoLetterCode = twoLetterCode;
        ThreeLetterCode = threeLetterCode;
        CountryName = countryName;
    }

    public static Country Create(string twoLetterCode, string threeLetterCode, string countryName)
    {
        if (string.IsNullOrWhiteSpace(countryName))
        {
            throw new InvalidCountryNameException(countryName);
        }

        return new Country(
            CountryTwoLetterCode.Create(twoLetterCode),
            CountryThreeLetterCode.Create(threeLetterCode),
            countryName.Trim().ToUpperInvariant());
}

}
