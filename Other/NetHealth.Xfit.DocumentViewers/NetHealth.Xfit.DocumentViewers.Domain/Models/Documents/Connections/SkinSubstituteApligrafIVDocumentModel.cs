

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SkinSubstituteApligrafIVDocumentModel : SkinSubstituteIVDocumentModel
    {
        public SkinSubstituteApligrafIVDocumentModel()
        {

        }

        public SkinSubstituteApligrafIVDocumentModel(SkinSubstituteIVDocumentModel document)
        {
            IVProperties.PatientInfo = document.IVProperties.PatientInfo;
            IVProperties.PrimaryInsurance = document.IVProperties.PrimaryInsurance;
            IVProperties.SecondaryInsurance = document.IVProperties.SecondaryInsurance;
            IVProperties.PrimaryICD9Code = document.IVProperties.PrimaryICD9Code;
            IVProperties.SecondaryICD9Code = document.IVProperties.SecondaryICD9Code;
            IVProperties.PrimaryICD10Code = document.IVProperties.PrimaryICD10Code;
            IVProperties.SecondaryICD10Code = document.IVProperties.SecondaryICD10Code;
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
