using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public  class DocumentPrintLayoutControlsSpecification : SpecificationBase<DocumentPrintLayoutControls>
    {
        public int? DocumentPrintLayoutControlID { get; set; }
     
        public override IQueryable<DocumentPrintLayoutControls> Filter(IQueryable<DocumentPrintLayoutControls> query)
        {
            if (this.DocumentPrintLayoutControlID.HasValue && DocumentPrintLayoutControlID != int.MinValue)
            {
                query = query.Where(d => d.DocumentPrintLayoutControlID == DocumentPrintLayoutControlID);
            }
           
            return query;
        }
    }
}
