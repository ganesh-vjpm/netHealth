using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentLibrarySpecification : SpecificationBase<DocumentLibrary>
    {
        public int? visitID { get; set; }
        public string documentType { get; set; }
        public int? Recactive { get; set; }

        public override IQueryable<DocumentLibrary> Filter(IQueryable<DocumentLibrary> query)
        {
            if (this.visitID.HasValue && this.visitID != int.MinValue)
                query = query.Where(d => d.VisitID == this.visitID);

            if (!string.IsNullOrEmpty(documentType))
                query = query.Where(d => d.DocumentType == this.documentType);
            if (this.Recactive.HasValue && this.Recactive != int.MinValue)
                query = query.Where(d => d.RecActive == this.Recactive);

            return query;
        }
    }
}
