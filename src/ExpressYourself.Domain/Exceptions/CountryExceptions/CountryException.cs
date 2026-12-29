using ExpressYourself.Domain.Exceptions.Enums;

namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public abstract class CountryException : Exception
    {
        public abstract ErrorCodes ErrorCode { get; }

        protected CountryException(string? message) : base(message){ }

        protected CountryException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
