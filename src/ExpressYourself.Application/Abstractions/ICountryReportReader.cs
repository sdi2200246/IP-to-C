using ExpressYourself.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Abstractions
{
    public interface ICountryReportReader
    {
        Task<IReadOnlyList<CountryInfoDto>> GetAsync(
            IReadOnlyCollection<string>? countryTwoLetterCodes, CancellationToken ct);
    }
}
