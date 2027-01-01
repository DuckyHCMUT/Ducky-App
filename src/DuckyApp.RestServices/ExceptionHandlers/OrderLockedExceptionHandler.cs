using DuckyApp.Business.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace DuckyApp.RestServices.ExceptionHandlers;

public class OrderLockedExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not OrderLockedException)
        {
            return false; // ほかの例外は、ここでは処理しない
        }

        await Results.Problem(
            detail: exception.Message,
            statusCode: StatusCodes.Status409Conflict).ExecuteAsync(httpContext);

        return true;
    }
}