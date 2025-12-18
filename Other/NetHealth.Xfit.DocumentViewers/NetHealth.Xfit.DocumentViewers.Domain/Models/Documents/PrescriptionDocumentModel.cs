
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PrescriptionDocumentModel : BaseDocumentModel
    {
        #region Properties

        public List<PhysicianOrdersCategoryItemModel> PhysicianOrders { get; set; }
        public List<ServiceModel> AncillaryServices { get; set; }
        public List<MedicationModel> Medications { get; set; }
        public List<PhysicianOrdersDocumentModel.ProductModel> Products { get; set; }

        public PrescriptionDocumentModel()
        {
            PhysicianOrders = new List<PhysicianOrdersCategoryItemModel>();
            AncillaryServices = new List<ServiceModel>();
            Medications = new List<MedicationModel>();
            Products = new List<PhysicianOrdersDocumentModel.ProductModel>();
        }

        #endregion

    }
}