using ExpressYourself.Application.Queries;
using FluentValidation;

namespace ExpressYourself.Application.Validation;

public sealed class LookupIpQueryValidator : AbstractValidator<LookupIpQuery>
{
    public LookupIpQueryValidator()
    {
        RuleFor(x => x.Address)
        .NotEmpty().WithMessage("IP address is required.")
        .Must(BeValidIpV4).WithMessage("'{PropertyValue}' is not a valid IPv4 address.");
    }
    private static bool BeValidIpV4(string address) =>
        !string.IsNullOrWhiteSpace(address)
        && address.Count(c => c == '.') == 3
        && System.Net.IPAddress.TryParse(address, out var ip)
        && ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;
}