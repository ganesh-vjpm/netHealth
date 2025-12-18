using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class PatientProtectedInformationRepository : IPatientProtectedInformationRepository
    {
        private readonly IDboContext<DocumentDataContext> _docDataContext;
        private readonly ILogService _logService;

        public PatientProtectedInformationRepository(IDboContext<DocumentDataContext> docDataContext, ILogService logService)
        {
            _docDataContext = docDataContext;
            _logService = logService;
        }

        public async Task<string> GetPatientSSN(int patientDocumentId)
        {
            try
            {
                var sql = @"SELECT DocumentId, dbo.DecryptEncryptedString(PatientSSN) as PatientSSN FROM tbl_ProtectedInformation_PatientDocument WHERE DocumentID = @documentId";

                var result = await _docDataContext.Set<PatientProtectedInformationModel>().FromSqlRaw($"{sql}", new SqlParameter("@documentId", patientDocumentId)).IgnoreQueryFilters()?.ToListAsync();

                return result?.FirstOrDefault()?.PatientSSN;
            }
            catch (Exception ex)
            {
                _logService.LogError(ex, "Error retrieving patient SSN");
                return null;
            }
        }
    }
}
