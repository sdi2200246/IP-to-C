using ExpressYourself.Domain.Exceptions.Enums;

namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public sealed class InvalidCountryNameException : CountryException
    {
        public override ErrorCodes ErrorCode =>  ErrorCodes.InvalidCountryName;
        public string CountryName { get; }
        public InvalidCountryNameException(string countryName) : base($"Invalid Country Name{countryName}")
        {
            CountryName = countryName;
        }
    }
}
