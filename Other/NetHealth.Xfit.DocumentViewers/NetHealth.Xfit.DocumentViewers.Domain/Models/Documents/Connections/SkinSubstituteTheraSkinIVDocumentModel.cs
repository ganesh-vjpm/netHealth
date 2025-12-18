

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SkinSubstituteTheraSkinIVDocumentModel : SkinSubstituteIVDocumentModel
    {
        public SkinSubstituteTheraSkinIVDocumentModel()
        {

        }

        public SkinSubstituteTheraSkinIVDocumentModel(SkinSubstituteIVDocumentModel document)
        {
            IVProperties.PatientInfo = document.IVProperties.PatientInfo;
            IVProperties.PrimaryInsurance = document.IVProperties.PrimaryInsurance;
            IVProperties.SecondaryInsurance = document.IVProperties.SecondaryInsurance;
            IVProperties.ICD9Codes = document.IVProperties.ICD9Codes;
            IVProperties.ICD10Codes = document.IVProperties.ICD10Codes;
            IVProperties.FacilityInfo = document.IVProperties.FacilityInfo;
            IVProperties.PhysicianInfo = document.IVProperties.PhysicianInfo;
            IVProperties.Wounds = document.IVProperties.Wounds;
            IVProperties.ProductOrder = document.IVProperties.ProductOrder;
            IVProperties.ProductName = document.IVProperties.ProductName;
            IVProperties.VendorName = document.IVProperties.VendorName;
            IVProperties.RequiredFieldsMissing = document.IVProperties.RequiredFieldsMissing;
            IVProperties.AlreadySent = document.IVProperties.AlreadySent;
            IVProperties.PhysicianInfo.PhysicianUserID = document.IVProperties.PhysicianInfo.PhysicianUserID;
            isDraft = document.isDraft;
            IVProperties.MissingRequiredFields = document.IVProperties.MissingRequiredFields;
            IVProperties.MissingRecommendedFields = document.IVProperties.MissingRecommendedFields;
        }
    }
}
