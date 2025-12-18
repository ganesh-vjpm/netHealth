using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface ILogService
    {
        void LogInfo(string message, string method = null);
        void LogError(Exception x = null, string message = null, string method = null);
        public void LogWarning(string message, string method = null);
    }
}
