using System.Diagnostics;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Pacagroup.Ecommerce.Application.UseCases.Common.Behaviors
{
    public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {

        private readonly Stopwatch _timer;

        private readonly ILogger<TRequest> _logger; //escribe los logs en consola

        public PerformanceBehavior(ILogger<TRequest> logger)
        {
            _timer = new Stopwatch();
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            _timer.Start();

            var response = await next();
            _timer.Stop();

            var ellapsedMilliseconds =  _timer.ElapsedMilliseconds;

            if (ellapsedMilliseconds > 10)
            {
                var requestName = typeof(TRequest).Name;
                _logger.LogWarning("Clean Architecture Long Running Request: {name} ({ellapsedMilliseconds} milliseconds) {@request}",
                requestName,
                ellapsedMilliseconds,
                JsonSerializer.Serialize(request));
            }

            return response;
        }
    }
}