using ExpressYourself.Domain.Exceptions.CountryExceptions;
namespace ExpressYourself.Domain.Values;

public readonly record struct CountryThreeLetterCode
{
    public string Value {get;}
    private CountryThreeLetterCode(string value) => Value = value;
    public static CountryThreeLetterCode Create(string input)
    {
        var code = input ?? throw new InvalidThreeLetterCodeException(input!);

        if (code.Length != 3 || !code.All(char.IsAsciiLetterUpper))
            throw new InvalidThreeLetterCodeException(input);
        return new CountryThreeLetterCode(code);
    }
    public override string ToString() => Value;
}