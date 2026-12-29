using ExpressYourself.Domain.Exceptions.Enums;

namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public sealed class InvalidTwoLetterCodeException : CountryException
    {
        public override ErrorCodes ErrorCode => ErrorCodes.InvalidTwoLetterCode;

        public string TwoLetterCode { get; }
        public InvalidTwoLetterCodeException(string twoLetterCode) : base($"Invalid Two Letter code.")
        {
            TwoLetterCode = twoLetterCode;
        }

    }
}
