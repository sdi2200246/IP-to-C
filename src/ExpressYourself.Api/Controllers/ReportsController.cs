using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Reports;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExpressYourself.Api.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly ISender _sender;

    public ReportsController(ISender sender)
    {
        _sender = sender;
    }

    // GET /api/reports/countries                    -> όλες οι χώρες
    // GET /api/reports/countries?codes=GR&codes=IT  -> μόνο αυτές
    [HttpGet("countries")]
    public async Task<ActionResult<IReadOnlyList<CountryInfoDto>>> GetCountryReport(
        [FromQuery] string[]? codes, CancellationToken ct)
    {
        var filter = (codes is null || codes.Length == 0) ? null : codes;
        return Ok(await _sender.Send(new CountryReportQuery(filter), ct));
    }
}