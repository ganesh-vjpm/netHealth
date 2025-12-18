using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Entities;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Contracts;
using System;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Services
{
    public class AuditLoggingService : IAuditLoggingService
    {
        private readonly IAuditLoggingRepository _auditLogRepository;
        private readonly ILogService _logger;

        public AuditLoggingService(IAuditLoggingRepository auditLogRepository, ILogService logger)
        {
            _auditLogRepository = auditLogRepository;
            _logger = logger;
        }

        public async Task Log(LoggingType loggingType, string loggingDescription, int userID, int facilityID, int? patientID, int? visitID, int? documentID, DateTime? visitDate)
        {
            try
            {
                //build the audit log entry
                var auditLogEntry = new AuditLog
                {
                    LoggingType = loggingType.ToString(),
                    LoggingDescription = loggingDescription,
                    UserID = userID,
                    FacilityID = facilityID,
                    PatientID = patientID,
                    VisitID = visitID,
                    DocumentID = documentID,
                    VisitDate = visitDate,
                    LogDateTime = DateTime.Now
                };
                // Add entry
                await _auditLogRepository.Add(auditLogEntry);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while logging audit entry. LoggingType: {loggingType}, UserID: {userID}, FacilityID: {facilityID}");
            }
        }
    }
}
