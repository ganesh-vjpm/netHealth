using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;
namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class CodeTableSpecification<T>: SpecificationBase<T> where T : BaseCodeTable
    {
        public int? Code { get; set; }

        public override IQueryable<T> Filter(IQueryable<T> query)
        {
            if (this.Code.HasValue && this.Code != int.MinValue)
                query = query.Where(f => f.Code == this.Code);

            return query;
        }
    }
    public class CompenentOfCareSpecification : CodeTableSpecification<ComponentOfCare>
    { 
    
    }
    public class VisitTypeSpecification : CodeTableSpecification<VisitType>
    {

    }
    public class PhysicianTitleSpecification : CodeTableSpecification<PhysicianTitle>
    {

    }

    public class PrimaryPayerSpecification : CodeTableSpecification<PrimaryPayer>
    {

    }
}
