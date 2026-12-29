using ExpressYourself.Domain.Exceptions.IpExceptions;
using ExpressYourself.Infrastructure.Ip2c.Exceptions;
using FluentValidation.Validators;

namespace ExpressYourself.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (InvalidIpAddressException ex)
        {
            logger.LogWarning("Rejected request: {Reason}", ex.Message);
            await WriteAsync(context, StatusCodes.Status400BadRequest, ex.ErrorCode.ToString());
        }
        catch (Ip2cContractException ex)
        {
            logger.LogWarning("ip2c contract violation for {Address}: {Body}", ex.Address, ex.ResponseBody);
            await WriteAsync(context, StatusCodes.Status502BadGateway, "The IP information provider returned an unexpected response.");
        }
        catch (FluentValidation.ValidationException ex)
        {
            var reason = string.Join("; ", ex.Errors.Select(e => e.ErrorMessage));
            logger.LogWarning("Rejected request: {Reason}", reason);
            await WriteAsync(context, StatusCodes.Status400BadRequest, reason);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
          
            await WriteAsync(context, StatusCodes.Status500InternalServerError, ex.ToString());
        }
       
    }

    private static Task WriteAsync(HttpContext context, int status, string message)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new { error = message });
    }
}