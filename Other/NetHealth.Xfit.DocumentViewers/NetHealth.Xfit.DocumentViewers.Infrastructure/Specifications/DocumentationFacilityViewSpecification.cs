using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentationFacilityViewSpecification : SpecificationBase<DocumentationFacilityView>
    {
        public int? FacilityId { get; set; }
        public byte? RecActive { get; set; }
        public string ReportType { get; set; }
        public bool? IsClinicalReport { get; set; }

        public int? DocumentationFacilityViewId { get; set; }

        public DocumentationFacilityViewSpecification()
        {
            this.FacilityId = null;
            this.RecActive = 1;
            this.ReportType = "";
            this.IsClinicalReport = null;
            this.DocumentationFacilityViewId = null;
        }

        public override IQueryable<DocumentationFacilityView> Filter(IQueryable<DocumentationFacilityView> query)
        {
            if (this.DocumentationFacilityViewId.HasValue)
            {
                query = query.Where(d => d.DocumentationFacilityViewId == this.DocumentationFacilityViewId.Value);
            }
            if (this.FacilityId.HasValue)
            {
                query = query.Where(d => d.FacilityID == this.FacilityId);
            }

            if (this.RecActive.HasValue)
            {
                query = query.Where(d => d.recActive == this.RecActive);
            }

            if (this.ReportType != "")
            {
                query = query.Where(d => d.ReportType.ToLower() == this.ReportType.ToLower());
            }

            if (this.IsClinicalReport.HasValue)
            {
                query = query.Where(d => d.IsClinicalReport == this.IsClinicalReport);
            }

            return query;
        }

    }
}
