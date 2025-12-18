

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SkinSubstituteTheraSkinOrderDocumentModel : SkinSubstituteOrderDocumentModel
    {
        public SkinSubstituteTheraSkinOrderDocumentModel()
        {

        }

        public SkinSubstituteTheraSkinOrderDocumentModel(SkinSubstituteOrderDocumentModel document)
        {
            OrderProperties.PatientName = document.OrderProperties.PatientName;
            OrderProperties.ProductName = document.OrderProperties.ProductName;
            OrderProperties.FacilityInfo = document.OrderProperties.FacilityInfo;
            OrderProperties.OrderInfo = document.OrderProperties.OrderInfo;
            OrderProperties.DeliveryInfo = document.OrderProperties.DeliveryInfo;
            OrderProperties.AlreadySent = document.OrderProperties.AlreadySent;
            OrderProperties.VendorName = document.OrderProperties.VendorName;
            OrderProperties.RequiredFieldsMissing = document.OrderProperties.RequiredFieldsMissing;
            OrderProperties.PhysicianUserID = document.OrderProperties.PhysicianUserID;
            OrderProperties.Wounds = document.OrderProperties.Wounds;
            OrderProperties.PreliminaryOrderSent = document.OrderProperties.PreliminaryOrderSent;
            OrderProperties.MissingRequiredFields = document.OrderProperties.MissingRequiredFields;
            OrderProperties.MissingRecommendedFields = document.OrderProperties.MissingRecommendedFields;
        }
    }
}
