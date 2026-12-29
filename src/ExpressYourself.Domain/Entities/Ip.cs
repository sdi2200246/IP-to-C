using ExpressYourself.Domain.Exceptions.IpExceptions;
using ExpressYourself.Domain.Values;

using System.Net;
using System.Net.Sockets;

namespace ExpressYourself.Domain.Entities
{
    public class Ip
    {
        public string Address { get; } //primary key
        public CountryTwoLetterCode? CountryTwoLetterCode { get; private set; } //Stayed the same for encapsulation
        public DateTime LastUpdatedAt { get; private set; }
        private Ip(){ } //F Core requires this for materialization  do not remove, do not add logic

        private Ip(string address, CountryTwoLetterCode? countryTwoLetterCode, DateTime lastUpdatedAt)
        {
            Address = address;
            CountryTwoLetterCode = countryTwoLetterCode;
            LastUpdatedAt = lastUpdatedAt;
        }

        public static Ip Create(string address, CountryTwoLetterCode? countryTwoLetterCode)
        {

            if (!IsValidIpv4Address(address))
                throw new InvalidIpAddressException(address);

            return new Ip(address, countryTwoLetterCode, DateTime.UtcNow);
        }

        public void Update(CountryTwoLetterCode? countryTwoLetterCode)
        {
            CountryTwoLetterCode = countryTwoLetterCode;
            LastUpdatedAt = DateTime.UtcNow;
        }

        private static bool IsValidIpv4Address(string? address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            return IPAddress.TryParse(address, out var ipv4) && ipv4.AddressFamily == AddressFamily.InterNetwork && ipv4.ToString() == address;
        }
    }
}
