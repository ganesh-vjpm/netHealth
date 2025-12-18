using System.Collections.Generic;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface ITherapyReportService
    {
        List<string> GetTherapyDocumentTypes(string discipline, bool isInPatientVisit, string viewControlName);
        string getClinicalReportTitle(string reportType, string discipline, string visitType);
    }
}
