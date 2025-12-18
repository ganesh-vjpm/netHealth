using NetHealth.DocumentEntities;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IHeaderFooterLayoutService
    {
        Task SetHeaderFooterProperties(BaseDocumentModel doc, DocumentFacilityOptionModel options, ICollection<FacilitySettingsItem> currentSettings, string visitAccountNumber, int? componentofCareId=null);
    }
}
