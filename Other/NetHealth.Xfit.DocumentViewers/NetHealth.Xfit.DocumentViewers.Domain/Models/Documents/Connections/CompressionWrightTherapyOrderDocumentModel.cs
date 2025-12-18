
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class CompressionWrightTherapyOrderDocumentModel : CompressionVendorOrderDocumentModel
    {
        public CompressionWrightTherapyOrderDocumentModel()
        {
            PatientInfo = new CompressionPatientInfoModel();
            PrimaryInsurance = new CompressionInsuranceInfoModel();
            SecondaryInsurance = new CompressionInsuranceInfoModel();
            TertiaryInsurance = new CompressionInsuranceInfoModel();
            HomeHealthAndPCPInfo = new CompressionHomeHealthAndPCPInfoModel();
            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();
            FacilityAndPhysicianInfo = new CompressionFacilityAndPhysicianInfoModel();
            Order = new CompressionProductOrderModel();
            MedicalNecessityDiagnosis = new CompressionMedicalNecessityDiagnosisModel();
            VendorName = string.Empty;
            RequiredFieldsMissing = false;
            AlreadySent = false;
            
            isDraft = false;
        }

        public CompressionWrightTherapyOrderDocumentModel(CompressionVendorOrderDocumentModel document)
        {
            PatientInfo = document.PatientInfo;
            PrimaryInsurance = document.PrimaryInsurance;
            SecondaryInsurance = document.SecondaryInsurance;
            TertiaryInsurance = document.TertiaryInsurance;
            HomeHealthAndPCPInfo = document.HomeHealthAndPCPInfo;
            ICD9Codes = document.ICD9Codes;
            ICD10Codes = document.ICD10Codes;
            FacilityAndPhysicianInfo = document.FacilityAndPhysicianInfo;
            Order = document.Order;
            MedicalNecessityDiagnosis = document.MedicalNecessityDiagnosis;
            ConditionDocumentID = document.ConditionDocumentID;
            VendorName = document.VendorName;
            RequiredFieldsMissing = document.RequiredFieldsMissing;
            AlreadySent = document.AlreadySent;
          
            isDraft = document.isDraft;
        }
    }
}
