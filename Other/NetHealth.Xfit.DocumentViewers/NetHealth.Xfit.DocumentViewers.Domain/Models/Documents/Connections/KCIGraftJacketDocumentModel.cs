
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
// base document is obsolete, breaks this
#pragma warning disable 612, 618
   
    public class SGMGraftjacketDocumentModel : SGMProductOrderDocumentModel
    {
        public SGMGraftjacketDocumentModel()
        {
            BillingShippingInfo = new SGMBillShipInfoModel();
            CustomerInfo = new SGMCustomerInfoModel();
            Orders = new List<SGMSuppliesForDeliveryModel>();
            RequiredFieldsMissing = false;
            ProductName = string.Empty;
            VendorName = string.Empty;
            AlreadySent = false;
            PreliminaryOrderSent = false;
            MissingRequiredFields = string.Empty;
            MissingRecommendedFields = string.Empty;
        }

        public SGMGraftjacketDocumentModel(SGMProductOrderDocumentModel document)
        {
            BillingShippingInfo = document.BillingShippingInfo;
            CustomerInfo = document.CustomerInfo;
            Orders = document.Orders;
            RequiredFieldsMissing = document.RequiredFieldsMissing;
            ProductName = document.ProductName;
            VendorName = document.VendorName;
            AlreadySent = document.AlreadySent;
            PhysicianUserID = document.PhysicianUserID;
            PreliminaryOrderSent = document.PreliminaryOrderSent;
            MissingRequiredFields = document.MissingRequiredFields;
            MissingRecommendedFields = document.MissingRecommendedFields;
        }
    }
#pragma warning restore 612, 618
}
