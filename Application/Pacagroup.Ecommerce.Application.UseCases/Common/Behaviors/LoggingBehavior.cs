using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Pacagroup.Ecommerce.Application.UseCases.Common.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {

        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            //pre step
            _logger.LogInformation("Clean Architecture Request Handling: {name} {@request}", typeof(TRequest).Name, JsonSerializer.Serialize(request));

            //next middleware
            var response = await next();

            //post step
             _logger.LogInformation("Clean Architecture Response Handling: {name} {@request}", typeof(TRequest).Name, JsonSerializer.Serialize(response));

             return response;
        }
    }
}