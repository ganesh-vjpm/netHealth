using System;

using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class FormattingService : IFormattingService
    {
        private readonly ILogService _logger;
        public FormattingService(ILogService logger)
        {
            _logger = logger;
        }
        public string GetFormattedDateString(DateTime? localSignatureDate, bool isTwentyFourHourTime, string timeZoneId)
        {
            if (!localSignatureDate.HasValue)
            {
                return string.Empty;
            }

            var signatureDate = localSignatureDate.Value.ToString(isTwentyFourHourTime ? "MM/dd/yyyy HH:mm:ss" : "MM/dd/yyyy hh:mm:ss tt");

            if (!string.IsNullOrWhiteSpace(timeZoneId))
            {
                TimeZoneInfo timeZone;
                try
                {
                    timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
                }
                catch (TimeZoneNotFoundException ex)
                {
                    _logger.LogError(ex, $"Time Zone with ID {timeZoneId} not found.");
                   
                    return signatureDate;
                }

                var timeZoneAbbreviation = GetAbbrevationForTimeZone(timeZone.Id);

                if (!string.IsNullOrWhiteSpace(timeZoneAbbreviation))
                {
                    signatureDate += $" ({timeZoneAbbreviation})";
                }
            }

            return signatureDate;
        }

        private static string GetAbbrevationForTimeZone(string timezone)
        {
            if (string.IsNullOrWhiteSpace(timezone))
                return "";

            switch (timezone.ToLower())
            {
                case "atlantic standard time":
                    return "AT";
                case "sa western standard time":
                    return "SAWST";
                case "eastern standard time":
                    return "ET";
                case "central standard time":
                    return "CT";
                case "mountain standard time":
                    return "MT";
                case "us mountain standard time":
                    return "MST";
                case "pacific standard time":
                    return "PT";
                case "alaskan standard time":
                    return "AKT";
                case "hawaiian standard time":
                    return "HST";
                case "aus eastern standard time":
                    return "CHST";
                default:
                    return "";
            }
        }
    }
}
