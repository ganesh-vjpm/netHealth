using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class VisitSpecification : SpecificationBase<Visit>
    {
        public int? VisitId { get; set; }
        public int? PatientId { get; set; }
        public override IQueryable<Visit> Filter(IQueryable<Visit> query)
        {
            if (VisitId != int.MinValue)
            {
                query = query.Where(d => d.VisitID == VisitId);
            }
            else if(PatientId != int.MinValue)
            {
                query = query.Where(d => d.PatientID == PatientId);
            }
            return query;
        }
    }
}
