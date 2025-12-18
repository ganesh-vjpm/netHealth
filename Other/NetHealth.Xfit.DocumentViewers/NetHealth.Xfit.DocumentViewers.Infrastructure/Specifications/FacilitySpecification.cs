using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class FacilitySpecification : SpecificationBase<Facility>
    {
        public int FacilityId { get; set; }
        public string FacilityName { get; set; }
        public int ParentFacilityId { get; set; }
        public bool? RecActive { get; set; }
        public string FacilityPreferenceName { get; set; }
        public string FacilityPublicId { get; set; }

        public FacilitySpecification()
        {
            this.FacilityId = int.MinValue;
            this.FacilityName = string.Empty;
            this.ParentFacilityId = int.MinValue;
            this.RecActive = null;
            this.FacilityPreferenceName = string.Empty;
            this.FacilityPublicId = string.Empty;
        }

        public override IQueryable<Facility> Filter(IQueryable<Facility> query)
        {
            if (this.FacilityId != int.MinValue)
            {
                query = query.Where(p => p.FacilityID == this.FacilityId);
            }

            if (this.ParentFacilityId != int.MinValue)
            {
                query = query.Where(p => p.ParentFacilityID == this.ParentFacilityId);
            }

            if (this.FacilityName != string.Empty)
            {
                query = query.Where(p => p.FacilityName == this.FacilityName);
            }

            if (this.RecActive.HasValue)
            {
                query = query.Where(p => p.recActive == this.RecActive);
            }            

            if (!string.IsNullOrEmpty(this.FacilityPublicId))
            {
                query = query.Where(f => f.PublicID.ToString() == this.FacilityPublicId);
            }

            return query;
        }
    }
}
