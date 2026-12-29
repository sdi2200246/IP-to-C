
namespace ExpressYourself.Infrastructure.Ip2c.Exceptions
{
    public sealed class Ip2cContractException(string address, string body)
    : Exception($"ip2c returned an invalid/unparseable response for '{address}': '{body}'.")
    {
        public string Address { get; } = address;
        public string ResponseBody { get; } = body;
    }

}
