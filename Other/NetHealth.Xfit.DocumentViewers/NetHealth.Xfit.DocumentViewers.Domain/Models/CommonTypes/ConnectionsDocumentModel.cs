
namespace NetHealth.Xfit.DocumentViewers.Domain
{
   public class ConnectionsDocumentModel:BaseDocumentModel
    {
        public int? VendorID { get; set; }
        public bool? UseOrderAndSignatureService { get; set; }
        public bool isDraft { get; set; }
    }
}
