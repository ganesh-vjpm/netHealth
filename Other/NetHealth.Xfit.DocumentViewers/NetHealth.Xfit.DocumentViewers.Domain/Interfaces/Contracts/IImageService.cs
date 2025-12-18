using NetHealth.WoundExpert.Collections;
using NetHealth.Xfit.DocumentViewers.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IImageService
    {
        Task<string> GetFacilityHeader(int facilityId);
        Task<string> GetFacilityBanner(int facilityId, int? componentofCareId);
        Task<List<ImageModel>> GetDocumentImages(int facilityId, WoundExpertFileType photoType, List<string> photoKeys);
        Task<string> GetDocumentImage(int facilityId, WoundExpertFileType imageType, string fileName);
    }
}
