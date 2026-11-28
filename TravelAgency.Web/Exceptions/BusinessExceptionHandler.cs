using Microsoft.AspNetCore.Diagnostics;

namespace TravelAgency.Web.Exceptions;

/// <summary>Превращает BusinessException в понятный ответ вместо ошибки 500.</summary>
public class BusinessExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not BusinessException businessException)
            return false; // остальные ошибки обработает стандартный механизм

        httpContext.Response.StatusCode = businessException.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(new { error = businessException.Message }, cancellationToken);
        return true;
    }
}
