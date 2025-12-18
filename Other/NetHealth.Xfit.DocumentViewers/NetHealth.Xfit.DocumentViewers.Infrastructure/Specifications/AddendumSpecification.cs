using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class AddendumSpecification : SpecificationBase<Addendum>
    {
        public int DocumentId { get; set; }

        public override IQueryable<Addendum> Filter(IQueryable<Addendum> query)
        {          
            return  query.Where(f => f.DocumentId == DocumentId);
        }

        
    }
}
