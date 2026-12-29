using ExpressYourself.Domain.Exceptions.CountryExceptions;
namespace ExpressYourself.Domain.Values;

public readonly record struct CountryTwoLetterCode
{
    public string Value { get; }

    private CountryTwoLetterCode(string value) => Value = value;

    public static CountryTwoLetterCode Create(string input)
    {
        var code = input ?? throw new InvalidTwoLetterCodeException(input!);

        if (code.Length != 2 || !code.All(char.IsAsciiLetterUpper))
            throw new InvalidTwoLetterCodeException(input);
        return new CountryTwoLetterCode(code);
    }
    public override string ToString() => Value;
}