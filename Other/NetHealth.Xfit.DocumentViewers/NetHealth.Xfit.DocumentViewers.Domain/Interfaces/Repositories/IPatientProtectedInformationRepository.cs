using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Repositories
{
    public interface IPatientProtectedInformationRepository
    {
        //Get Patient SSN
        Task<string> GetPatientSSN(int patientDocumentId);
    }
}
