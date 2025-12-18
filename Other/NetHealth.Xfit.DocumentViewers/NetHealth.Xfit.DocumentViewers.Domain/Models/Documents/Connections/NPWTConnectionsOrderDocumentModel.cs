

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class NPWTConnectionsOrderDocumentModel : ConnectionsDocumentModel
    {
        public bool AllRequiredFieldsComplete { get; set; }
        public bool PreliminaryOrderSent { get; set; }

               public int? PhysicianID { get; set; }
    }
}
