using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IFormattingService
    {
        string GetFormattedDateString(DateTime? localSignatureDate, bool isTwentyFourHourTime, string timeZoneId);
    }
}
