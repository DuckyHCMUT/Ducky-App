using DuckyApp.Business.Exceptions;
using DuckyApp.Dtos.RequestDto;
using Microsoft.AspNetCore.Diagnostics;

namespace DuckyApp.RestServices.ExceptionHandlers;

public class OrderUnavailableExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not OrderUnavailableException)
        {
            return false; // ほかの例外は、ここでは処理しない
        }

        // 自動の400と同じ形で、理由を返す
        await Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [nameof(UpdateShipmentRequestDto.OrderIds)] = [exception.Message]
        }).ExecuteAsync(httpContext);

        return true;
    }
}
