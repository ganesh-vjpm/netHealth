using System;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Contracts
{
    public interface IAuditLoggingService
    {
        Task Log(LoggingType loggingType, string loggingDescription, int userID, int facilityID, int? patientID, int? visitID, int? documentID, DateTime? visitDate);
    }
}
