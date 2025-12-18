using System;
using Microsoft.Extensions.Logging;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class LogService : ILogService
    {
        private readonly ILogger<LogService> _logger;

        public LogService(ILogger<LogService> log)
        {
            _logger = log;
        }

        public void LogInfo(string message, string method = null)
        {
            _logger.LogInformation("Message:{message}, Method:{method}, host:{host}, Utc Date:{utcDate}", message, method, System.Environment.MachineName, DateTime.UtcNow);
        }

        public void LogWarning(string message, string method = null)
        {
            _logger.LogWarning("Message:{message}, Method:{method}, host:{host}, Utc Date:{utcDate}", message, method, System.Environment.MachineName, DateTime.UtcNow);
        }


        public void LogError(Exception x = null, string message = null, string method = null)
        {
            string errorMsg = message;
            if (x != null)
            {
                (string msg, string stackTrace) = GetExceptionMessageAndStacktrace(x);
                errorMsg = $"{(string.IsNullOrWhiteSpace(message) ? string.Empty : message + "; ")}{msg}";
            }

            _logger.LogError(x, "Message:{message}, Method:{method}, host:{host}, Utc Date:{utcDate}", message, method, System.Environment.MachineName, DateTime.UtcNow);

        }

        public (string msg, string stacktrace) GetExceptionMessageAndStacktrace(Exception x)
        {
            var msg = $"Exception: {x?.Message};";
            var stacktrace = $"{x?.StackTrace}; ";

            var result = GetFormattedInnerException(x?.InnerException, 0);
            if (!string.IsNullOrWhiteSpace(result.msg))
                msg += result.msg;
            if (!string.IsNullOrWhiteSpace(result.stacktrace))
                stacktrace += result.stacktrace;
            return (msg, stacktrace);
        }


        private (string msg, string stacktrace) GetFormattedInnerException(Exception x, int level)
        {
            if (x == null) return (string.Empty, string.Empty);

            var msg = $" Inner Exception: {x.Message};";
            var stacktrace = $" Inner Exception: {x.StackTrace};";
            var looplevel = level + 1;
            if (x.InnerException != null && level < 5)
            {
                var result = GetFormattedInnerException(x.InnerException, looplevel);
                if (!string.IsNullOrWhiteSpace(result.msg))
                    msg += result.msg;
                if (!string.IsNullOrWhiteSpace(result.stacktrace))
                    stacktrace += result.stacktrace;
            }

            return (msg, stacktrace);
        }


    }
}
