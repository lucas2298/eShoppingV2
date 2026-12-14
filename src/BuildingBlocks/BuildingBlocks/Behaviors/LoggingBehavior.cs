using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Behaviors;

public partial class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : notnull
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Information,
        Message = "[START] Handle request={RequestName} - Response={Response} - RequestData={RequestData}")]
    private static partial void LogRequestStarted(ILogger logger, string requestName, string response, object requestData);

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Warning,
        Message = "[PERFORMANCE] The request {Request} took {TimeTaken} seconds.")]
    private static partial void LogSlowRequest(ILogger logger, string request, int timeTaken);

    [LoggerMessage(
        EventId = 3,
        Level = LogLevel.Information,
        Message = "[END] Handled {Request} with {Response}")]
    private static partial void LogRequestHandled(ILogger logger, string request, string response);

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        LogRequestStarted(logger, typeof(TRequest).Name, typeof(TResponse).Name, request);
        var timer = new Stopwatch();
        timer.Start();

        var response = await next();
        
        timer.Stop();
        var timeTaken = timer.Elapsed;
        if (timeTaken.Seconds > 3) // if the request is greater than 3 seconds, then log the warnings
            LogSlowRequest(logger, typeof(TRequest).Name, timeTaken.Seconds);

        LogRequestHandled(logger, typeof(TRequest).Name, typeof(TResponse).Name);
        return response;
    }
}