using Microsoft.Extensions.Logging;
using WatchDog;

namespace Pacagroup.Ecommerce.Transversal.Logging;

public class AppLogger<T> : IAppLogger<T>
{

    private readonly ILogger<T> _logger;

    public AppLogger(ILogger<T> logger)
    {
        _logger = logger;
    }

    public void LogDebug(string message, params object[] args)
    {
        _logger.LogDebug(message, args);
    }

    public void LogError(string message, params object[] args)
    {
        _logger.LogError(message, args);
        WatchLogger.Log(message);
    }

    public void LogError(Exception e, string message, params object[] args)
    {
        _logger.LogError(e, message, args);
        WatchLogger.Log(message);
    }

    public void LogInformation(string message, params object[] args)
    {
        _logger.LogInformation(message, args);
        WatchLogger.Log(message);
    }

    public void LogWarning(string message, params object[] args)
    {
        _logger.LogWarning(message, args);
        WatchLogger.Log(message);
    }
}
