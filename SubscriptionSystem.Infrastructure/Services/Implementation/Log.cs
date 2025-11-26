using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SubscriptionSystem.Domain.Interfaces.IServices;


namespace SubscriptionSystem.Infrastructure.Services.Implementation;
public class Log : ILog
{
    private readonly string _logPath;
    private readonly IConfiguration _config;
    private readonly ILogger<Log> _logger;
    public Log(IConfiguration config, ILogger<Log> logger)
    {
        _config = config;
        _logger = logger;
        _logPath = _config.GetSection("LogPath").Value!;
    }


    static private readonly object WriteLock = new object();
    public void Write(string Method, string Message)
    {
        try
        {
            lock (WriteLock)
            {
                if (!Directory.Exists(_logPath))
                {
                    Directory.CreateDirectory(_logPath);
                }
                var logFilePath = Path.Combine(_logPath, $"{DateTime.Today:dd-MMM-yyyy}.txt");
                using (var Writer = new StreamWriter(logFilePath, true))
                {
                    Writer.WriteLine($"~ {DateTime.Now:dd-MMM-yyyy HH:mm:ss fff} | Method: {Method} | Message: {Message}");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error writing log for Method: {Method} | Message: {Message} | Log Exception: {ex.Message}");
        }
    }

}
