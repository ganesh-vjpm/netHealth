using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class CustomPharmacySpecification : SpecificationBase<CustomPharmacy>
    {
        public int CustomPharmacyID { get; set; }       

        public CustomPharmacySpecification()
        {
            this.CustomPharmacyID = int.MinValue;            
        }

        public override IQueryable<CustomPharmacy> Filter(IQueryable<CustomPharmacy> query)
        {
            if (this.CustomPharmacyID != int.MinValue)
            {
                query = query.Where(p => p.CustomPharmacyID == this.CustomPharmacyID);
            }

            return query;
        }
    }
}
