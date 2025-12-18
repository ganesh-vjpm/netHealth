using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ClinicianSpecification : SpecificationBase<Clinician>
    {
        public int? ClinicianId { get; set; }
        public override IQueryable<Clinician> Filter(IQueryable<Clinician> query)
        {
            if (this.ClinicianId.HasValue && this.ClinicianId != int.MinValue)
            {
                query = query.Where(d => d.ClinicianID == this.ClinicianId);
            }
            return query;
        }

    }
}
