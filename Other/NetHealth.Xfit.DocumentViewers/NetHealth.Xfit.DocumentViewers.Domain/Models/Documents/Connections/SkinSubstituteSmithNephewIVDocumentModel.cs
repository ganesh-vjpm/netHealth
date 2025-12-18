

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SkinSubstituteSmithNephewIVDocumentModel : SkinSubstituteIVDocumentModel
    {
        public SkinSubstituteSmithNephewIVDocumentModel()
        {

        }

        public SkinSubstituteSmithNephewIVDocumentModel(SkinSubstituteIVDocumentModel document)
        {
            IVProperties.PatientInfo = document.IVProperties.PatientInfo;
            IVProperties.PrimaryInsurance = document.IVProperties.PrimaryInsurance;
            IVProperties.SecondaryInsurance = document.IVProperties.SecondaryInsurance;
            IVProperties.TertiaryInsurance = document.IVProperties.TertiaryInsurance;
            IVProperties.ResearchInfo = document.IVProperties.ResearchInfo;
            IVProperties.PrimaryICD9Code = document.IVProperties.PrimaryICD9Code;
            IVProperties.SecondaryICD9Code = document.IVProperties.SecondaryICD9Code;
            IVProperties.PrimaryICD10Code = document.IVProperties.PrimaryICD10Code;
            IVProperties.SecondaryICD10Code = document.IVProperties.SecondaryICD10Code;
            IVProperties.FacilityInfo = document.IVProperties.FacilityInfo;
            IVProperties.PhysicianInfo = document.IVProperties.PhysicianInfo;
            IVProperties.Wounds = document.IVProperties.Wounds;
            IVProperties.ICD10Codes = document.IVProperties.ICD10Codes;
            IVProperties.ICD9Codes = document.IVProperties.ICD9Codes;
            IVProperties.ProductInfo = document.IVProperties.ProductInfo;
            IVProperties.ProcedureInfo = document.IVProperties.ProcedureInfo;

            IVProperties.ProcedureInfo = document.IVProperties.ProcedureInfo;
            IVProperties.ProductInfo = document.IVProperties.ProductInfo;
            IVProperties.LabResults = document.IVProperties.LabResults;
            IVProperties.ResearchWounds = document.IVProperties.ResearchWounds;
            IVProperties.Notes = document.IVProperties.Notes;
            IVProperties.Signature = document.IVProperties.Signature;
            IVProperties.ProductOrder = document.IVProperties.ProductOrder;
            IVProperties.ProductName = document.IVProperties.ProductName;
            IVProperties.VendorName = document.IVProperties.VendorName;
            IVProperties.RequiredFieldsMissing = document.IVProperties.RequiredFieldsMissing;
            IVProperties.AlreadySent = document.IVProperties.AlreadySent;
            IVProperties.Acknowledgement = document.IVProperties.Acknowledgement;
            IVProperties.PhysicianInfo.PhysicianUserID = document.IVProperties.PhysicianInfo.PhysicianUserID;
            IVProperties.MissingRequiredFields = document.IVProperties.MissingRequiredFields;
            IVProperties.MissingRecommendedFields = document.IVProperties.MissingRecommendedFields;
            IVProperties.SupportingDocuments = document.IVProperties.SupportingDocuments;
            IVProperties.TunnelingLocations = document.IVProperties.TunnelingLocations;
            IVProperties.UnderminingLocations = document.IVProperties.UnderminingLocations;
            isDraft = document.isDraft;
            IVProperties.ProcedureInfo = document.IVProperties.ProcedureInfo;
            IVProperties.PhysicianInfo = document.IVProperties.PhysicianInfo;

        }
    }
}
